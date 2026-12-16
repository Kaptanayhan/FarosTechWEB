using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DevExpress.Data.Exceptions;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Docs.v1;
using Google.Apis.Docs.v1.Data;
using Google.Apis.Drive.v3;
using Google.Apis.Drive.v3.Data;
using Google.Apis.Services;

namespace G_Office.Core;

public class GoogleDriveFile
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string ParentId { get; set; }
    public string ParentName { get; set; }
    public string MimeType { get; set; }
    public long? Size { get; set; }
    public string WebViewLink { get; set; }
}

public class GoogleDriveService
{
    private DriveService _service;
    private DocsService _docsService;
    private readonly ITenantContextService _contextService;

    private string _rootFolderId;
    private string _cachedTempFolderId; // TEMP Klasör ID Cache'i

    public string RootFolderId
    {
        get
        {
            EnsureInitialized();
            return _rootFolderId;
        }
    }

    public GoogleDriveService(ITenantContextService contextService)
    {
        _contextService = contextService;
    }

    private void EnsureInitialized()
    {
        if (_service != null && _docsService != null) return;

        var tenant = _contextService.TenantObject as ApplicationTenant;

        if (tenant == null || tenant.GoogleDriveKeyFile == null)
            throw new UserFriendlyException("Google Drive ayarları eksik. Lütfen sistem yöneticisine danışın.");

        this.Initialize(tenant);
    }

    public void InitializeFromContext(ITenantContextService context)
    {
        var tenant = context.TenantObject as ApplicationTenant;
        if (tenant != null)
        {
            this.Initialize(tenant);
        }
    }

    public void Initialize(ApplicationTenant tenant)
    {
        if (tenant == null || tenant.GoogleDriveKeyFile == null) return;

        try
        {
            _rootFolderId = tenant.GoogleBaseFolderId;

            var stream = new MemoryStream();
            tenant.GoogleDriveKeyFile.SaveToStream(stream);
            stream.Position = 0;

            var credential = GoogleCredential.FromStream(stream)
                .CreateScoped(
                    DriveService.Scope.Drive,
                    DocsService.Scope.Documents
                );

            var initializer = new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "G-Office-App"
            };

            _service = new DriveService(initializer);
            _docsService = new DocsService(initializer);
        }
        catch (Exception ex)
        {
            _service = null;
            _docsService = null;
            throw new Exception($"Google servisleri başlatılamadı: {ex.Message}");
        }
    }

    public async Task<string> CreateFolderAsync(string folderName, string parentFolderId)
    {
        EnsureInitialized();
        string actualParentId = string.IsNullOrEmpty(parentFolderId) ? RootFolderId : parentFolderId;

        var newFolder = new Google.Apis.Drive.v3.Data.File()
        {
            Name = folderName,
            MimeType = "application/vnd.google-apps.folder",
            Parents = new List<string> { actualParentId }
        };

        var createRequest = _service.Files.Create(newFolder);
        createRequest.SupportsAllDrives = true;
        var createdFolder = await createRequest.ExecuteAsync().ConfigureAwait(false);

        return createdFolder.Id;
    }

    public async Task MergeTextFieldsAsync(string fileId, Dictionary<string, string> values)
    {
        EnsureInitialized();
        if (values == null || !values.Any()) return;

        var requests = new List<Request>();
        foreach (var item in values)
        {
            requests.Add(new Request()
            {
                ReplaceAllText = new ReplaceAllTextRequest()
                {
                    ContainsText = new SubstringMatchCriteria() { Text = item.Key, MatchCase = false },
                    ReplaceText = item.Value ?? ""
                }
            });
        }

        var batchUpdate = new BatchUpdateDocumentRequest() { Requests = requests };
        await _docsService.Documents.BatchUpdate(batchUpdate, fileId).ExecuteAsync().ConfigureAwait(false);
    }

    public async Task MergeImageFieldsAsync(string fileId, string placeholder, byte[] imageBytes, string parentFolderId)
    {
        EnsureInitialized();

        string imageUrl = await EvrenselBinaryImageToGoogledocs(imageBytes, parentFolderId, $"{placeholder}.png").ConfigureAwait(false);
        if (string.IsNullOrEmpty(imageUrl)) return;

        string objectId = await FindInlineObjectByAltTitleAsync(fileId, placeholder).ConfigureAwait(false);
        if (string.IsNullOrEmpty(objectId)) return;

        var requests = new List<Request> {
            new Request {
                ReplaceImage = new ReplaceImageRequest {
                    ImageObjectId = objectId,
                    Uri = imageUrl,
                    ImageReplaceMethod = "CENTER_CROP"
                }
            }
        };

        await _docsService.Documents.BatchUpdate(new BatchUpdateDocumentRequest { Requests = requests }, fileId).ExecuteAsync().ConfigureAwait(false);
    }

    public async Task<string> CopyFileAsync(string fileId, string newName, string targetFolderId)
    {
        EnsureInitialized();
        var driveFile = new Google.Apis.Drive.v3.Data.File
        {
            Name = newName,
            Parents = new List<string> { targetFolderId }
        };

        var request = _service.Files.Copy(driveFile, fileId);
        request.SupportsAllDrives = true;
        request.Fields = "id";

        var result = await request.ExecuteAsync().ConfigureAwait(false);
        return result.Id;
    }

    public async Task MakeFilePublicAsync(string fileId)
    {
        EnsureInitialized();
        if (_service == null || string.IsNullOrEmpty(fileId)) return;

        try
        {
            var permission = new Google.Apis.Drive.v3.Data.Permission()
            {
                Role = "writer",
                Type = "anyone"
            };

            var request = _service.Permissions.Create(permission, fileId);
            request.SupportsAllDrives = true;
            await request.ExecuteAsync().ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Yetki Verme Hatası: " + ex.Message);
        }
    }

    public async Task<bool> DeleteFolderAsync(string folderId)
    {
        EnsureInitialized();
        try
        {
            var fileMetadata = new Google.Apis.Drive.v3.Data.File
            {
                Trashed = true
            };

            var request = _service.Files.Update(fileMetadata, folderId);
            request.SupportsAllDrives = true;

            await request.ExecuteAsync().ConfigureAwait(false);
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"Google API Silme Hatası: {ex.Message}", ex);
        }
    }

    public async Task<string> GetOrCreateFolderAsync(string folderName, string parentFolderId)
    {
        EnsureInitialized();
        string actualParentId = string.IsNullOrEmpty(parentFolderId) ? RootFolderId : parentFolderId;

        if (string.IsNullOrEmpty(actualParentId) || actualParentId == ".")
        {
            throw new Exception("[HATA]: Klasör oluşturulacak Parent ID bulunamadı!");
        }

        var listRequest = _service.Files.List();
        listRequest.Q = $"name = '{folderName}' and '{actualParentId}' in parents and mimeType = 'application/vnd.google-apps.folder' and trashed = false";
        listRequest.SupportsAllDrives = true;
        listRequest.IncludeItemsFromAllDrives = true;

        try
        {
            var result = await listRequest.ExecuteAsync().ConfigureAwait(false);
            var folder = result.Files.FirstOrDefault();

            if (folder != null) return folder.Id;

            return await CreateFolderAsync(folderName, actualParentId).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            throw new Exception($"[Drive Klasör Hatası]: ID '{actualParentId}' için işlem yapılamadı. Detay: {ex.Message}");
        }
    }

    public async Task<List<GoogleDriveFile>> GetFilesAsync(string folderId)
    {
        EnsureInitialized();
        if (_service == null || string.IsNullOrEmpty(folderId)) return new List<GoogleDriveFile>();
        try
        {
            var request = _service.Files.List();
            request.Q = $"'{folderId}' in parents and trashed = false";
            request.Fields = "files(id, name, size, mimeType, webViewLink)";
            request.SupportsAllDrives = true;
            request.IncludeItemsFromAllDrives = true;

            var response = await request.ExecuteAsync().ConfigureAwait(false);
            return response.Files.Select(f => new GoogleDriveFile
            {
                Id = f.Id,
                Name = f.Name,
                MimeType = f.MimeType,
                Size = f.Size,
                WebViewLink = f.WebViewLink
            }).ToList();
        }
        catch { return new List<GoogleDriveFile>(); }
    }

    public async Task<List<GoogleDriveFile>> GetAllGoogleTemplatesRecursiveAsync(string folderId, string currentFolderName = null)
    {
        EnsureInitialized();
        if (_service == null || string.IsNullOrEmpty(folderId)) return new List<GoogleDriveFile>();

        var allFiles = new List<GoogleDriveFile>();
        try
        {
            if (string.IsNullOrEmpty(currentFolderName)) currentFolderName = "TEMPLATES";

            var fileRequest = _service.Files.List();
            fileRequest.Q = $"'{folderId}' in parents and trashed=false and (" +
                            "mimeType='application/vnd.google-apps.document' or " +
                            "mimeType='application/vnd.google-apps.spreadsheet')";
            fileRequest.Fields = "files(id, name)";
            fileRequest.SupportsAllDrives = true;
            fileRequest.IncludeItemsFromAllDrives = true;

            var result = await fileRequest.ExecuteAsync().ConfigureAwait(false);
            if (result.Files != null)
            {
                foreach (var f in result.Files)
                {
                    allFiles.Add(new GoogleDriveFile
                    {
                        Id = f.Id,
                        Name = f.Name,
                        ParentId = folderId,
                        ParentName = currentFolderName
                    });
                }
            }

            var folderRequest = _service.Files.List();
            folderRequest.Q = $"'{folderId}' in parents and mimeType='application/vnd.google-apps.folder' and trashed=false";
            folderRequest.Fields = "files(id, name)";
            folderRequest.SupportsAllDrives = true;
            folderRequest.IncludeItemsFromAllDrives = true;

            var folders = await folderRequest.ExecuteAsync().ConfigureAwait(false);
            if (folders.Files != null)
            {
                foreach (var subFolder in folders.Files)
                {
                    var subFiles = await GetAllGoogleTemplatesRecursiveAsync(subFolder.Id, subFolder.Name).ConfigureAwait(false);
                    allFiles.AddRange(subFiles);
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Google Scan Error: " + ex.Message);
        }
        return allFiles;
    }

    public async Task<List<string>> GetDocumentPlaceholdersAsync(string fileId)
    {
        EnsureInitialized();
        if (_service == null || string.IsNullOrEmpty(fileId)) return new List<string>();

        try
        {
            var request = _service.Files.Export(fileId, "text/plain");
            using (var stream = new MemoryStream())
            {
                await request.DownloadAsync(stream).ConfigureAwait(false);
                stream.Position = 0;
                using (var reader = new StreamReader(stream))
                {
                    string content = await reader.ReadToEndAsync().ConfigureAwait(false);
                    var regex = new Regex(@"(\{\{.*?\}\}|\[\[.*?\]\])");
                    var matches = regex.Matches(content);

                    return matches.Cast<Match>()
                                  .Select(m => m.Value.Trim())
                                  .Distinct()
                                  .ToList();
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Placeholder Tarama Hatası: " + ex.Message);
            return new List<string>();
        }
    }

    public async Task<bool> UpdateOrGrantAccessAsync(string folderId, string userEmail, string role = "writer")
    {
        EnsureInitialized();
        if (_service == null || string.IsNullOrEmpty(folderId) || string.IsNullOrEmpty(userEmail)) return false;

        try
        {
            var requestList = _service.Permissions.List(folderId);
            requestList.Fields = "permissions(id, emailAddress, role)";
            requestList.SupportsAllDrives = true;
            var permissionsList = await requestList.ExecuteAsync().ConfigureAwait(false);

            var existingPermission = permissionsList.Permissions?.FirstOrDefault(p =>
                string.Equals(p.EmailAddress, userEmail, StringComparison.OrdinalIgnoreCase));

            if (existingPermission != null)
            {
                if (existingPermission.Role != role)
                {
                    var permissionUpdate = new Google.Apis.Drive.v3.Data.Permission() { Role = role };
                    var updateRequest = _service.Permissions.Update(permissionUpdate, folderId, existingPermission.Id);
                    updateRequest.SupportsAllDrives = true;
                    await updateRequest.ExecuteAsync().ConfigureAwait(false);
                }
                return true;
            }
            else
            {
                var permissionCreate = new Google.Apis.Drive.v3.Data.Permission()
                {
                    Role = role,
                    Type = "user",
                    EmailAddress = userEmail
                };
                var createRequest = _service.Permissions.Create(permissionCreate, folderId);
                createRequest.SendNotificationEmail = false;
                createRequest.SupportsAllDrives = true;
                await createRequest.ExecuteAsync().ConfigureAwait(false);
                return true;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Yetki Güncelleme Hatası: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> GrantAccessByIdAsync(string folderId, string userEmail, string role = "writer")
    {
        EnsureInitialized();
        if (_service == null || string.IsNullOrEmpty(folderId) || string.IsNullOrEmpty(userEmail)) return false;

        try
        {
            var permission = new Google.Apis.Drive.v3.Data.Permission()
            {
                Role = role,
                Type = "user",
                EmailAddress = userEmail
            };

            var request = _service.Permissions.Create(permission, folderId);
            request.SendNotificationEmail = false;
            request.SupportsAllDrives = true;

            await request.ExecuteAsync().ConfigureAwait(false);
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Yetki Verme Hatası: {ex.Message}");
            return false;
        }
    }

    public async Task<string> FindInlineObjectByAltTitleAsync(string documentId, string altTitle)
    {
        EnsureInitialized();
        var doc = await _docsService.Documents.Get(documentId).ExecuteAsync().ConfigureAwait(false);

        if (doc.InlineObjects == null) return null;

        foreach (var obj in doc.InlineObjects)
        {
            var embeddedObject = obj.Value.InlineObjectProperties?.EmbeddedObject;
            if (embeddedObject == null) continue;

            string title = embeddedObject.Title?.Trim() ?? "";
            string description = embeddedObject.Description?.Trim() ?? "";

            if (title.Equals(altTitle, StringComparison.OrdinalIgnoreCase) ||
                description.Equals(altTitle, StringComparison.OrdinalIgnoreCase))
            {
                return obj.Key;
            }
        }
        return null;
    }

    public async Task<List<string>> GetImageAltTitlesAsync(string fileId)
    {
        EnsureInitialized();
        var titles = new List<string>();
        try
        {
            var doc = await _docsService.Documents.Get(fileId).ExecuteAsync().ConfigureAwait(false);
            if (doc.InlineObjects != null)
            {
                foreach (var entry in doc.InlineObjects)
                {
                    var title = entry.Value.InlineObjectProperties?.EmbeddedObject?.Title?.Trim();
                    if (!string.IsNullOrEmpty(title)) titles.Add(title);

                    var desc = entry.Value.InlineObjectProperties?.EmbeddedObject?.Description?.Trim();
                    if (!string.IsNullOrEmpty(desc) && !titles.Contains(desc)) titles.Add(desc);
                }
            }
        }
        catch { }
        return titles.Distinct().ToList();
    }

    public async Task<string> EvrenselBinaryImageToGoogledocs(byte[] imageBytes, string parentFolderId, string fileName = "TEMP_IMAGE.png")
    {
        EnsureInitialized();
        if (imageBytes == null || imageBytes.Length == 0) return null;

        try
        {
            string actualParentId = string.IsNullOrEmpty(parentFolderId) ? RootFolderId : parentFolderId;

            if (string.IsNullOrEmpty(_cachedTempFolderId))
            {
                _cachedTempFolderId = await GetOrCreateFolderAsync("TEMP", actualParentId).ConfigureAwait(false);
            }

            var fileMetadata = new Google.Apis.Drive.v3.Data.File()
            {
                Name = $"{Guid.NewGuid()}_{fileName}",
                MimeType = "image/png",
                Parents = new List<string> { _cachedTempFolderId }
            };

            using (var stream = new MemoryStream(imageBytes))
            {
                var uploadRequest = _service.Files.Create(fileMetadata, stream, "image/png");
                uploadRequest.SupportsAllDrives = true;
                uploadRequest.Fields = "id";
                await uploadRequest.UploadAsync().ConfigureAwait(false);
                var uploadedFile = uploadRequest.ResponseBody;

                var permission = new Google.Apis.Drive.v3.Data.Permission() { Type = "anyone", Role = "reader" };
                var permReq = _service.Permissions.Create(permission, uploadedFile.Id);
                permReq.SupportsAllDrives = true;
                await permReq.ExecuteAsync().ConfigureAwait(false);

                return $"https://drive.google.com/uc?export=download&id={uploadedFile.Id}";
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"[Drive Upload]: {ex.Message}");
        }
    }

    public async Task<bool> TestAndReplaceAltTextImageAsync(string fileId, string targetTag)
    {
        EnsureInitialized();
        var doc = await _docsService.Documents.Get(fileId).ExecuteAsync().ConfigureAwait(false);
        string foundObjectId = null;

        if (doc.InlineObjects != null)
        {
            foreach (var entry in doc.InlineObjects)
            {
                var obj = entry.Value.InlineObjectProperties?.EmbeddedObject;
                string title = obj?.Title?.Trim();
                string desc = obj?.Description?.Trim();

                if (string.Equals(title, targetTag, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(desc, targetTag, StringComparison.OrdinalIgnoreCase))
                {
                    foundObjectId = entry.Key;
                    break;
                }
            }
        }

        if (!string.IsNullOrEmpty(foundObjectId))
        {
            var requests = new List<Request>
            {
                new Request
                {
                    ReplaceImage = new ReplaceImageRequest
                    {
                        ImageObjectId = foundObjectId,
                        Uri = "https://www.google.com/images/branding/googlelogo/2x/googlelogo_color_272x92dp.png",
                        ImageReplaceMethod = "CENTER_CROP"
                    }
                }
            };

            try
            {
                await _docsService.Documents.BatchUpdate(new BatchUpdateDocumentRequest { Requests = requests }, fileId).ExecuteAsync().ConfigureAwait(false);
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Replace Hatası: " + ex.Message);
                return false;
            }
        }
        return false;
    }

    public async Task<bool> RevokeAccessByIdAsync(string folderId, string userEmail)
    {
        EnsureInitialized();
        if (_service == null || string.IsNullOrEmpty(folderId) || string.IsNullOrEmpty(userEmail)) return false;

        try
        {
            var requestList = _service.Permissions.List(folderId);
            requestList.Fields = "permissions(id, emailAddress)";
            requestList.SupportsAllDrives = true;
            var permissionsList = await requestList.ExecuteAsync().ConfigureAwait(false);

            var existingPermission = permissionsList.Permissions?.FirstOrDefault(p =>
                string.Equals(p.EmailAddress, userEmail, StringComparison.OrdinalIgnoreCase));

            if (existingPermission != null)
            {
                var deleteRequest = _service.Permissions.Delete(folderId, existingPermission.Id);
                deleteRequest.SupportsAllDrives = true;
                await deleteRequest.ExecuteAsync().ConfigureAwait(false);
            }
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Yetki Kaldırma Hatası: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> CheckAccessByIdAsync(string folderId, string userEmail)
    {
        EnsureInitialized();
        if (_service == null || string.IsNullOrEmpty(folderId) || string.IsNullOrEmpty(userEmail)) return false;

        try
        {
            var request = _service.Permissions.List(folderId);
            request.Fields = "permissions(id, emailAddress)";
            var response = await request.ExecuteAsync().ConfigureAwait(false);

            return response.Permissions.Any(p =>
                !string.IsNullOrEmpty(p.EmailAddress) &&
                p.EmailAddress.Equals(userEmail, StringComparison.OrdinalIgnoreCase));
        }
        catch
        {
            return false;
        }
    }
}
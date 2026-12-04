using System;
using System.IO;

namespace ZkPdksApp
{
    public enum CloudStorageType
    {
        None,
        GoogleDrive,
        OneDrive
    }

    public static class CloudStorageService
    {
        public static string GetOneDriveFolderPath()
        {
            try
            {
                // 1. Ortam Değişkenleri
                string od = Environment.GetEnvironmentVariable("OneDriveConsumer");
                if (!string.IsNullOrEmpty(od) && Directory.Exists(od)) return od;

                od = Environment.GetEnvironmentVariable("OneDriveCommercial");
                if (!string.IsNullOrEmpty(od) && Directory.Exists(od)) return od;

                od = Environment.GetEnvironmentVariable("OneDrive");
                if (!string.IsNullOrEmpty(od) && Directory.Exists(od)) return od;

                // 2. Kullanıcı Profil Klasörü Altı
                string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                string candidate = Path.Combine(userProfile, "OneDrive");
                if (Directory.Exists(candidate)) return candidate;

                // 3. Registry Kontrolü (HKEY_CURRENT_USER\Software\Microsoft\OneDrive\Accounts)
                try
                {
                    using (var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\OneDrive\Accounts\Personal"))
                    {
                        if (key != null)
                        {
                            var userFolder = key.GetValue("UserFolder") as string;
                            if (!string.IsNullOrEmpty(userFolder) && Directory.Exists(userFolder)) return userFolder;
                        }
                    }
                    using (var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\OneDrive\Accounts\Business1"))
                    {
                        if (key != null)
                        {
                            var userFolder = key.GetValue("UserFolder") as string;
                            if (!string.IsNullOrEmpty(userFolder) && Directory.Exists(userFolder)) return userFolder;
                        }
                    }
                }
                catch { }
            }
            catch { }
            return null;
        }

        public static string GetGoogleDriveFolderPath()
        {
            try
            {
                // 1. Google Drive Desktop sanal sürücüsü (Genellikle G:\)
                string[] possibleLetters = new[] { "G:\\", "H:\\", "I:\\", "F:\\" };
                foreach (var letter in possibleLetters)
                {
                    if (Directory.Exists(letter))
                    {
                        string myDrive = Path.Combine(letter, "My Drive");
                        if (Directory.Exists(myDrive)) return myDrive;

                        string driveIm = Path.Combine(letter, "Drive'ım");
                        if (Directory.Exists(driveIm)) return driveIm;

                        return letter;
                    }
                }

                // 2. Kullanıcı Profil Klasörü Altı
                string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                string candidate = Path.Combine(userProfile, "Google Drive");
                if (Directory.Exists(candidate)) return candidate;

                // 3. Registry veya Local AppData kontrolü
                string localApp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                string gdConfig = Path.Combine(localApp, "Google", "DriveFS");
                if (Directory.Exists(gdConfig))
                {
                    // Eğer DriveFS klasörü varsa ama harf atanmamışsa kullanıcı profil yolunu dene
                    if (Directory.Exists(candidate)) return candidate;
                }
            }
            catch { }
            return null;
        }

        public static bool IsOneDriveAvailable => !string.IsNullOrEmpty(GetOneDriveFolderPath());
        public static bool IsGoogleDriveAvailable => !string.IsNullOrEmpty(GetGoogleDriveFolderPath());

        public static bool CopyToCloud(string sourceFilePath, CloudStorageType cloudType, out string destinationPath, out string errorMessage)
        {
            destinationPath = null;
            errorMessage = null;

            try
            {
                if (!File.Exists(sourceFilePath))
                {
                    errorMessage = string.Format(LocalizationService.Get("Cloud_SourceNotFound"), sourceFilePath);
                    return false;
                }

                string fileName = Path.GetFileName(sourceFilePath);
                string targetDir = null;

                if (cloudType == CloudStorageType.OneDrive)
                {
                    string odPath = GetOneDriveFolderPath();
                    if (string.IsNullOrEmpty(odPath))
                    {
                        errorMessage = LocalizationService.Get("Cloud_NotFoundOneDrive");
                        return false;
                    }
                    targetDir = Path.Combine(odPath, "ZKTeco_PDKS_Raporlari");
                }
                else if (cloudType == CloudStorageType.GoogleDrive)
                {
                    string gdPath = GetGoogleDriveFolderPath();
                    if (string.IsNullOrEmpty(gdPath))
                    {
                        errorMessage = LocalizationService.Get("Cloud_NotFoundGoogleDrive");
                        return false;
                    }
                    targetDir = Path.Combine(gdPath, "ZKTeco_PDKS_Raporlari");
                }
                else
                {
                    errorMessage = LocalizationService.Get("Cloud_InvalidType");
                    return false;
                }

                if (!Directory.Exists(targetDir))
                {
                    Directory.CreateDirectory(targetDir);
                }

                destinationPath = Path.Combine(targetDir, fileName);
                File.Copy(sourceFilePath, destinationPath, true);
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                Logger.LogException("CloudStorageService.CopyToCloud", ex);
                return false;
            }
        }
    }
}

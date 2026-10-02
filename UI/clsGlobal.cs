
using BL;

using System;
using System.ComponentModel;
using System.IO;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public static class clsGlobal
    {
        public static clsUser CurrentUser { get; set; } = null;

        public static string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DVLD",
            "TempLoginInfo.txt");


        public static async Task SaveUserNamePassword(bool fillData = true)
        {
            if (!fillData)
            {
                await clsFileManager.WriteAllTextAsync(
                    filePath,
                    string.Empty);

                return;
            }

            await clsFileManager.WriteAllTextAsync(
                filePath,
                CurrentUser.UserName + "," + CurrentUser.Password);
        }


        public static async Task<(string username, string password)> GetUserNamePassword()
        {
            string content =
                await clsFileManager.ReadAllContentAsync(filePath);

            if (string.IsNullOrWhiteSpace(content))
                return ("", "");

            string[] usernameAndPassword = content.Split(',');

            if (usernameAndPassword.Length < 2)
                return ("", "");

            return (
                usernameAndPassword[0],
                usernameAndPassword[1]);
        }



        public static string GetEnumDescription(Enum value) //works for all enums not a specfic type
        {
            var field = value.GetType().GetField(value.ToString()); //this gets the type name for EX: enType and then gets the Field for Ex:New so this gets the field info with the descreption

            var attribute = (DescriptionAttribute)
                Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)); //get the custom Descreption 

            return attribute?.Description ?? value.ToString(); // return if got
        }
        public static List<string> GetEnumDescriptions<T>() where T : Enum
        {
            return Enum.GetValues(typeof(T))
                .Cast<Enum>()
                .Select(value => GetEnumDescription(value))
                .ToList();
        }

        public static class clsFileManager
        {
            private static readonly Encoding Utf8NoBom =
                new UTF8Encoding(false);

            #region Read

            public static async Task<string[]> ReadAllLinesAsync(string path)
            {
                EnsureFileExists(path);
                return await File.ReadAllLinesAsync(path).ConfigureAwait(false);
            }

            public static async Task<string> ReadAllContentAsync(string path)
            {
                EnsureFileExists(path);
                return await File.ReadAllTextAsync(path)
                    .ConfigureAwait(false);
            }

            #endregion


            #region Create

            public static Task CreateFileAsync(string path)
            {
                EnsureFileExists(path);
                return Task.CompletedTask;
            }

            public static async Task<bool> TryCreateFileAsync(string path)
            {
                try
                {
                    await CreateFileAsync(path).ConfigureAwait(false);
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            #endregion


            #region Try Read

            public static async Task<(bool Success, string[] Lines)> TryReadFileLinesAsync(string path)
            {
                try
                {
                    return (true,
                        await ReadAllLinesAsync(path).ConfigureAwait(false));
                }
                catch
                {
                    return (false, null);
                }
            }

            public static async Task<(bool Success, string Content)> TryReadFileContentAsync(string path)
            {
                try
                {
                    return (true,
                        await ReadAllContentAsync(path).ConfigureAwait(false));
                }
                catch
                {
                    return (false, null);
                }
            }

            #endregion


            #region Write

            public static async Task AppendLineAsync(string path, string line)
            {
                EnsureFileExists(path);

                bool needsNewLine = false;

                using (FileStream stream = File.OpenRead(path))
                {
                    if (stream.Length > 0)
                    {
                        stream.Seek(-1, SeekOrigin.End);
                        needsNewLine = stream.ReadByte() != '\n';
                    }
                }

                if (needsNewLine)
                {
                    await File.AppendAllTextAsync(
                        path,
                        Environment.NewLine,
                        Utf8NoBom).ConfigureAwait(false);
                }

                await File.AppendAllTextAsync(
                    path,
                    line + Environment.NewLine,
                    Utf8NoBom).ConfigureAwait(false);
            }

            public static async Task WriteAllLinesAsync(string path, string[] lines)
            {
                EnsureFileExists(path);

                await File.WriteAllLinesAsync(path, lines)
                    .ConfigureAwait(false);
            }

            public static async Task WriteAllTextAsync(string path, string text)
            {
                EnsureFileExists(path);

                await File.WriteAllTextAsync(path, text, Utf8NoBom)
                    .ConfigureAwait(false);
            }

            #endregion


            #region Delete

            public static Task<bool> DeleteFileAsync(string path)
            {
                if (!File.Exists(path))
                    return Task.FromResult(false);

                File.Delete(path);
                return Task.FromResult(true);
            }

            public static Task<bool> CreateDirectoryAsync(string path)
            {
                if (Directory.Exists(path))
                    return Task.FromResult(false);

                EnsureDirectoryExists(path);
                return Task.FromResult(true);
            }

            public static Task<bool> DeleteDirectoryAsync(string path)
            {
                if (!Directory.Exists(path))
                    return Task.FromResult(false);

                Directory.Delete(path);

                return Task.FromResult(true);
            }

            #endregion


            #region Private

            private static void EnsureFileExists(string path)
            {
                path = Path.GetFullPath(path);

                if (!File.Exists(path))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                    File.Create(path).Close();
                }
            }

            private static void EnsureDirectoryExists(string path)
            {
                path = Path.GetFullPath(path);
                Directory.CreateDirectory(path);
            }

            #endregion
        }
    }

}


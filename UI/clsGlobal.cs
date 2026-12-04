
using BL;

using System;
using System.ComponentModel;
using System.IO;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
namespace UI
{
    public static class clsGlobal
    {
        public static clsUser CurrentUser { get; set; } = null;

        private const string RegistryPath = @"HKEY_CURRENT_USER\Software\DVLD";

        public static string PasswordNonHashed { get; set; }


        public static bool SaveUserNamePasswordRegistry(bool fillData = true)
        {
            try
            {
               string username = fillData ? CurrentUser?.UserName ?? string.Empty : string.Empty;
               string password = fillData ? PasswordNonHashed ?? string.Empty : string.Empty;

                Registry.SetValue(RegistryPath, "UserName", username);
                Registry.SetValue(RegistryPath, "Password", password);
                return true;
            }
            catch (Exception ex)
            {
               
                return false;
            }
        }

        public static async Task<(string username, string password)> GetUserNamePasswordRegistry()
        {
            try
            {
               string username = Registry.GetValue(RegistryPath, "UserName", string.Empty)?.ToString() ?? string.Empty;
               string password = Registry.GetValue(RegistryPath, "Password", string.Empty)?.ToString() ?? string.Empty;

                return (username, password);
            }
            catch (Exception ex)
            {
                // Log the error
                return (string.Empty, string.Empty);
            }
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

        public static String ComputeSha256Hash(string input)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(input);
                byte[] hash = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            }
        }

    }

}


using System.Text.Json;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace CryptoMonitoring
{
    internal static class Program
    {
        public static List<User> users;
        public static int currentUserIndex;
        [STAThread]
        static void Main()
        {
            users = new List<User>();
            DeserialazeUsers();
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());

        }

        public static void SerialazeUsers()
        {
            string json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });

            using (StreamWriter sw = new StreamWriter("users.json"))
            {
                sw.WriteLine(json);
            }
        }

        public static void DeserialazeUsers()
        {
            if (File.Exists("users.json"))
            {
                using (StreamReader sr = new StreamReader("users.json"))
                {
                    string json = sr.ReadToEnd();
                    users = JsonSerializer.Deserialize<List<User>>(json);
                }
            }
        }
    }
}
using System.Data;
using System.Data.SQLite;
using System.Runtime.InteropServices;
using AssetProtector.Shared;

namespace AssetProtector.Services
{
    public class DatabaseService
    {
        private string DBPath;
        private string DBFile;
        private string DBVersion;
        private SQLiteConnection MyConnection;
        

        public DatabaseService()
        {

            DBPath = FileSystem.AppDataDirectory;
            DBFile = "AssetProtector.db";
            DBVersion = "1";
            string FileName = $"{DBPath}/{DBFile}{DBVersion}";

            if (!File.Exists(DBPath)) 
            {
                // Create Database here
            
            }



            try
            {
                MyConnection = new SQLiteConnection($"Data Source = {DBPath}/{DBFile}{DBVersion}");

                if (ConnectionState.Open != MyConnection.State)
                {
                    MyConnection.Open();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}

using CV_app;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Concurrent;
using System.IO;
using Xunit;

namespace CV_app.Core.Tests
{
    public class DatabaseMigrationTests
    {
        [Fact]
        public void CreatesRequiredParametersAndPersistsApostrophes()
        {
            string directory = Path.Combine(
                Path.GetTempPath(),
                "cv-app-db-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            string databasePath = Path.Combine(directory, "app.cfg");

            try
            {
                using (var database = new ZDatabase(databasePath))
                {
                    ConcurrentDictionary<string, AppParam_CCD> parameters =
                        database.GetParams<AppParam_CCD>("app_ccd");

                    Assert.Contains("xstart", parameters.Keys);
                    Assert.Contains("lasercontent", parameters.Keys);
                    Assert.Contains("matchthreshold", parameters.Keys);

                    parameters["lasercontent"].value = "O'Ring 123";

                    ConcurrentDictionary<string, AppParam_CCD> reloaded =
                        database.GetParams<AppParam_CCD>("app_ccd");
                    Assert.Equal("O'Ring 123", reloaded["lasercontent"].value);
                }
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }

        [Fact]
        public void PopulatesImageSaveChoicesAndRepairsLegacyRows()
        {
            string directory = Path.Combine(
                Path.GetTempPath(),
                "cv-app-db-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            string databasePath = Path.Combine(directory, "app.cfg");

            try
            {
                using (var database = new ZDatabase(databasePath))
                {
                    ConcurrentDictionary<string, AppParam_CCD> parameters =
                        database.GetParams<AppParam_CCD>("app_ccd");
                    Assert.Equal("list", parameters["imagesave"].type);
                    Assert.Equal("null,ng,all", parameters["imagesave"].setting);
                }

                using (var connection = new SqliteConnection("Data Source=" + databasePath))
                {
                    connection.Open();
                    using (SqliteCommand command = connection.CreateCommand())
                    {
                        command.CommandText =
                            "UPDATE app_ccd SET setting='' WHERE ename='imagesave';";
                        command.ExecuteNonQuery();
                    }
                }

                using (var database = new ZDatabase(databasePath))
                {
                    ConcurrentDictionary<string, AppParam_CCD> parameters =
                        database.GetParams<AppParam_CCD>("app_ccd");
                    Assert.Equal("null,ng,all", parameters["imagesave"].setting);
                }
            }
            finally
            {
                if (Directory.Exists(directory))
                    Directory.Delete(directory, true);
            }
        }
    }
}

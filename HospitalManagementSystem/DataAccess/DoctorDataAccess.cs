using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using Microsoft.Data.SqlClient;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.DataAccess
{
    public class DoctorDataAccess
    {
        public static readonly (string FullName, string KoreanName, string Gender, string Specialization, string Phone, string Email, string Room, string Season, string PhotoFile)[] DrRomanticRoster =
        {
            ("Master Kim (Boo Yong-joo)", "김사부 / 부용주", "Male", "Heart", "+82 33-560-0001", "kimsabu@doldam.kr", "Surgery Suite 1", "Seasons 1, 2 & 3", "master_kim.png"),
            ("Dr. Kang Dong-joo", "강동주", "Male", "General", "+82 33-560-0002", "kang.dongjoo@doldam.kr", "Trauma Suite 101", "Season 1 & Season 3", "kang_dongjoo.png"),
            ("Dr. Yoon Seo-jung", "윤서정", "Female", "Heart", "+82 33-560-0003", "yoon.seojung@doldam.kr", "ER Fast Track 102", "Season 1 & Season 3", "yoon_seojung.png"),
            ("Dr. Seo Woo-jin", "서우진", "Male", "General", "+82 33-560-0005", "seo.woojin@doldam.kr", "Surgery Suite 104", "Season 2 & Season 3", "seo_woojin.png"),
            ("Dr. Cha Eun-jae", "차은재", "Female", "Lung", "+82 33-560-0006", "cha.eunjae@doldam.kr", "Cardiac Clinic 203", "Season 2 & Season 3", "cha_eunjae.png"),
            ("Dr. Park Min-guk", "박민국", "Male", "Cancer", "+82 33-560-0004", "park.minguk@doldam.kr", "Director Suite 401", "Season 2 & Season 3", "park_minguk.png"),
            ("Dr. Cha Jin-man", "차진만", "Male", "Heart", "+82 33-560-0007", "cha.jinman@doldam.kr", "Trauma Chief Suite 501", "Season 3", "cha_jinman.png"),
            ("Dr. Bae Moon-jeong (\"Dr. Bones\")", "배문정", "Male", "General", "+82 33-560-0008", "bae.bones@doldam.kr", "Bone & Joint Clinic 301", "Season 2 & Season 3", "bae_moonjeong.png"),
            ("Dr. Yoon Ah-reum", "윤아름", "Female", "General", "+82 33-560-0009", "yoon.ahreum@doldam.kr", "ER Observation 106", "Season 2 & Season 3", "yoon_ahreum.png"),
            ("Dr. Jung In-soo", "정인수", "Male", "General", "+82 33-560-0010", "jung.insoo@doldam.kr", "ER Lead Room 105", "Seasons 1, 2 & 3", "jung_insoo.png"),
            ("Dr. Do In-beom", "도인범", "Male", "General", "+82 33-560-0011", "do.inbeom@doldam.kr", "Surgery Clinic 103", "Season 1 & Season 2", "do_inbeom.png"),
            ("Dr. Lee Sun-woong", "이선웅", "Male", "Lung", "+82 33-560-0012", "lee.sunwoong@doldam.kr", "Fellow Station 205", "Season 3", "lee_sunwoong.png"),
            ("Dr. Jang Dong-hwa", "장동화", "Male", "General", "+82 33-560-0013", "jang.donghwa@doldam.kr", "Resident Room 108", "Season 3", "jang_donghwa.png"),
            ("Dr. Yang Ho-joon", "양호준", "Male", "Cancer", "+82 33-560-0014", "yang.hojoon@doldam.kr", "Clinic Room 107", "Season 2 & Season 3", "yang_hojoon.png"),
            ("Dr. Nam Do-il", "남도일", "Male", "General", "+82 33-560-0015", "nam.doil@doldam.kr", "OR Prep 201", "Seasons 1, 2 & 3", "nam_doil.png"),
            ("Dr. Shim Hye-jin", "심혜진", "Female", "General", "+82 33-560-0016", "shim.hyejin@doldam.kr", "ICU Office 204", "Season 2", "shim_hyejin.png"),
            ("Dr. Yeo Woon-young", "여운영", "Male", "General", "+82 33-560-0017", "director.yeo@doldam.kr", "Clinic Room 202", "Season 1 & Season 2", "yeo_woonyoung.png"),
            ("Dr. Song Hyun-chul", "송현철", "Male", "General", "+82 33-560-0018", "song.hyunchul@doldam.kr", "Geosan Liaison Suite 303", "Season 1 & Season 2", "song_hyunchul.png")
        };

        private static bool _rosterChecked = false;

        public static void EnsureDrRomanticRoster(bool force = false)
        {
            if (_rosterChecked && !force) return;

            try
            {
                if (DatabaseHelper.IsPostgreSql)
                {
                    // For PostgreSQL, Docker's init_postgres.sql initializes and seeds the schema.
                    // We simply verify if any doctors exist. If table is empty, seed the 18 doctors.
                    int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Doctors") ?? 0);
                    if (count == 0 || force)
                    {
                        foreach (var doc in DrRomanticRoster)
                        {
                            string upsertSql = @"
                                INSERT INTO Doctors (FullName, KoreanName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable)
                                VALUES (@FullName, @KoreanName, @Gender, @Specialization, @PhoneNumber, @Email, @RoomNumber, @Season, @PhotoPath, TRUE, TRUE)
                                ON CONFLICT (DoctorID) DO NOTHING;";

                            SqlParameter[] prms = new[]
                            {
                                new SqlParameter("@FullName", doc.FullName),
                                new SqlParameter("@KoreanName", doc.KoreanName),
                                new SqlParameter("@Gender", doc.Gender),
                                new SqlParameter("@Specialization", doc.Specialization),
                                new SqlParameter("@PhoneNumber", doc.Phone),
                                new SqlParameter("@Email", doc.Email),
                                new SqlParameter("@RoomNumber", doc.Room),
                                new SqlParameter("@Season", doc.Season),
                                new SqlParameter("@PhotoPath", doc.PhotoFile)
                            };
                            DatabaseHelper.ExecuteNonQuery(upsertSql, prms);
                        }
                    }
                    _rosterChecked = true;
                    return;
                }

                // SQL Server path
                string alterSql = @"
                    IF OBJECT_ID('dbo.Doctors', 'U') IS NOT NULL
                    BEGIN
                        IF COL_LENGTH('dbo.Doctors', 'PhotoPath') IS NULL
                            ALTER TABLE dbo.Doctors ADD PhotoPath NVARCHAR(255) NULL;
                        IF COL_LENGTH('dbo.Doctors', 'Season') IS NULL
                            ALTER TABLE dbo.Doctors ADD Season NVARCHAR(50) NULL;
                        IF COL_LENGTH('dbo.Doctors', 'IsAvailable') IS NULL
                            ALTER TABLE dbo.Doctors ADD IsAvailable BIT NOT NULL DEFAULT 1;
                    END";
                DatabaseHelper.ExecuteNonQuery(alterSql);

                CleanDummyDoctorsAndSyncRoster();
                _rosterChecked = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"EnsureDrRomanticRoster exception: {ex.Message}");
            }
        }

        public static bool CleanDummyDoctorsAndSyncRoster()
        {
            try
            {
                if (DatabaseHelper.IsPostgreSql)
                {
                    return true;
                }

                string cleanUsersSql = @"
                    IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL
                    BEGIN
                        DELETE FROM dbo.Users 
                        WHERE Username IN ('dr.smith', 'dr.sarah', 'dr.johnson', 'dr.chen', 'dr.davis', 'dr.wilson')
                           OR FullName LIKE '%Smith%' 
                           OR FullName LIKE '%Sarah Johnson%'
                           OR FullName LIKE '%System Administrator%';

                        UPDATE dbo.Users SET Password = 'doldam123';

                        IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'admin')
                            INSERT INTO dbo.Users (Username, Password, FullName, Role, IsActive) VALUES ('admin', 'doldam123', 'Chief Jang Gi-tae (Doldam Admin)', 'Admin', 1);

                        IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'kimsabu')
                            INSERT INTO dbo.Users (Username, Password, FullName, Role, IsActive) VALUES ('kimsabu', 'doldam123', 'Master Kim (Dr. Boo Yong-joo)', 'Doctor', 1);
                    END";
                DatabaseHelper.ExecuteNonQuery(cleanUsersSql);

                foreach (var doc in DrRomanticRoster)
                {
                    string upsertSql = @"
                        IF EXISTS (SELECT 1 FROM Doctors WHERE FullName = @FullName)
                        BEGIN
                            UPDATE Doctors 
                            SET Gender = @Gender,
                                Specialization = @Specialization,
                                PhoneNumber = @PhoneNumber,
                                Email = @Email,
                                RoomNumber = @RoomNumber,
                                Season = @Season,
                                PhotoPath = @PhotoPath,
                                IsActive = 1
                            WHERE FullName = @FullName;
                        END
                        ELSE
                        BEGIN
                            INSERT INTO Doctors (FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, IsActive, IsAvailable, Season, PhotoPath)
                            VALUES (@FullName, @Gender, @Specialization, @PhoneNumber, @Email, @RoomNumber, 1, 1, @Season, @PhotoPath);
                        END";

                    SqlParameter[] prms = new[]
                    {
                        new SqlParameter("@FullName", doc.FullName),
                        new SqlParameter("@Gender", doc.Gender),
                        new SqlParameter("@Specialization", doc.Specialization),
                        new SqlParameter("@PhoneNumber", doc.Phone),
                        new SqlParameter("@Email", doc.Email),
                        new SqlParameter("@RoomNumber", doc.Room),
                        new SqlParameter("@Season", doc.Season),
                        new SqlParameter("@PhotoPath", doc.PhotoFile)
                    };

                    DatabaseHelper.ExecuteNonQuery(upsertSql, prms);
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error cleaning dummy doctors: {ex.Message}");
                return false;
            }
        }

        public DataTable GetAllDoctors()
        {
            EnsureDrRomanticRoster();

            string query = @"SELECT DoctorID, FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsAvailable, IsActive 
                             FROM Doctors 
                             ORDER BY DoctorID ASC";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public List<Doctor> GetActiveDoctors()
        {
            EnsureDrRomanticRoster();

            List<Doctor> list = new List<Doctor>();
            string query = DatabaseHelper.IsPostgreSql
                ? @"SELECT DoctorID, FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsAvailable, IsActive 
                   FROM Doctors 
                   WHERE IsActive = TRUE 
                   ORDER BY DoctorID ASC"
                : @"SELECT DoctorID, FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsAvailable, IsActive 
                   FROM Doctors 
                   WHERE IsActive = 1 
                   ORDER BY DoctorID ASC";

            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Doctor
                {
                    DoctorID = Convert.ToInt32(row["DoctorID"]),
                    FullName = row["FullName"].ToString() ?? "",
                    Gender = row["Gender"]?.ToString() ?? "Male",
                    Specialization = row["Specialization"].ToString() ?? "",
                    PhoneNumber = row["PhoneNumber"].ToString() ?? "",
                    Email = row["Email"]?.ToString(),
                    RoomNumber = row["RoomNumber"]?.ToString(),
                    Season = row["Season"]?.ToString() ?? "Seasons 1-3",
                    PhotoPath = row["PhotoPath"]?.ToString(),
                    IsAvailable = row.Table.Columns.Contains("IsAvailable") && row["IsAvailable"] != DBNull.Value && Convert.ToBoolean(row["IsAvailable"]),
                    IsActive = Convert.ToBoolean(row["IsActive"])
                });
            }
            return list;
        }

        public DataTable SearchDoctors(string keyword, string specialization = "All", string status = "All")
        {
            string query = @"SELECT DoctorID, FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsAvailable, IsActive 
                             FROM Doctors 
                             WHERE 1=1 ";

            List<SqlParameter> parameters = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += " AND (FullName LIKE @Keyword OR Specialization LIKE @Keyword OR PhoneNumber LIKE @Keyword OR RoomNumber LIKE @Keyword OR Season LIKE @Keyword)";
                parameters.Add(new SqlParameter("@Keyword", $"%{keyword.Trim()}%"));
            }

            if (!string.IsNullOrWhiteSpace(specialization) && specialization != "All")
            {
                query += " AND Specialization = @Spec";
                parameters.Add(new SqlParameter("@Spec", specialization));
            }

            if (status == "Active")
            {
                query += DatabaseHelper.IsPostgreSql ? " AND IsActive = TRUE" : " AND IsActive = 1";
            }
            else if (status == "Inactive")
            {
                query += DatabaseHelper.IsPostgreSql ? " AND IsActive = FALSE" : " AND IsActive = 0";
            }

            query += " ORDER BY DoctorID ASC";

            return DatabaseHelper.ExecuteQuery(query, parameters.ToArray());
        }

        public List<string> GetSpecializations()
        {
            List<string> specs = new List<string>();
            string query = "SELECT DISTINCT Specialization FROM Doctors WHERE Specialization IS NOT NULL AND Specialization <> '' ORDER BY Specialization";
            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            foreach (DataRow row in dt.Rows)
            {
                specs.Add(row["Specialization"].ToString()!);
            }
            return specs;
        }

        public int AddDoctor(Doctor doctor)
        {
            string query = DatabaseHelper.IsPostgreSql
                ? @"INSERT INTO Doctors (FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable)
                   VALUES (@FullName, @Gender, @Specialization, @PhoneNumber, @Email, @RoomNumber, @Season, @PhotoPath, @IsActive, @IsAvailable)
                   RETURNING DoctorID;"
                : @"INSERT INTO Doctors (FullName, Gender, Specialization, PhoneNumber, Email, RoomNumber, Season, PhotoPath, IsActive, IsAvailable)
                   VALUES (@FullName, @Gender, @Specialization, @PhoneNumber, @Email, @RoomNumber, @Season, @PhotoPath, @IsActive, @IsAvailable);
                   SELECT SCOPE_IDENTITY();";

            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@FullName", doctor.FullName.Trim()),
                new SqlParameter("@Gender", doctor.Gender),
                new SqlParameter("@Specialization", doctor.Specialization.Trim()),
                new SqlParameter("@PhoneNumber", doctor.PhoneNumber.Trim()),
                new SqlParameter("@Email", (object?)doctor.Email?.Trim() ?? DBNull.Value),
                new SqlParameter("@RoomNumber", (object?)doctor.RoomNumber?.Trim() ?? DBNull.Value),
                new SqlParameter("@Season", (object?)doctor.Season?.Trim() ?? "Seasons 1-3"),
                new SqlParameter("@PhotoPath", (object?)doctor.PhotoPath?.Trim() ?? DBNull.Value),
                new SqlParameter("@IsActive", doctor.IsActive),
                new SqlParameter("@IsAvailable", doctor.IsAvailable)
            };

            object? result = DatabaseHelper.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result);
        }

        public bool UpdateDoctor(Doctor doctor)
        {
            string query = @"UPDATE Doctors 
                             SET FullName = @FullName, 
                                 Gender = @Gender, 
                                 Specialization = @Specialization, 
                                 PhoneNumber = @PhoneNumber, 
                                 Email = @Email, 
                                 RoomNumber = @RoomNumber, 
                                 Season = @Season, 
                                 PhotoPath = @PhotoPath,
                                 IsActive = @IsActive,
                                 IsAvailable = @IsAvailable
                             WHERE DoctorID = @DoctorID";

            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@DoctorID", doctor.DoctorID),
                new SqlParameter("@FullName", doctor.FullName.Trim()),
                new SqlParameter("@Gender", doctor.Gender),
                new SqlParameter("@Specialization", doctor.Specialization.Trim()),
                new SqlParameter("@PhoneNumber", doctor.PhoneNumber.Trim()),
                new SqlParameter("@Email", (object?)doctor.Email?.Trim() ?? DBNull.Value),
                new SqlParameter("@RoomNumber", (object?)doctor.RoomNumber?.Trim() ?? DBNull.Value),
                new SqlParameter("@Season", (object?)doctor.Season?.Trim() ?? "Seasons 1-3"),
                new SqlParameter("@PhotoPath", (object?)doctor.PhotoPath?.Trim() ?? DBNull.Value),
                new SqlParameter("@IsActive", doctor.IsActive),
                new SqlParameter("@IsAvailable", doctor.IsAvailable)
            };

            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteDoctor(int doctorId)
        {
            string query = "DELETE FROM Doctors WHERE DoctorID = @DoctorID";
            SqlParameter[] parameters = new[] { new SqlParameter("@DoctorID", doctorId) };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public static string? ResolvePhotoPath(string? filename)
        {
            if (string.IsNullOrWhiteSpace(filename)) return null;

            if (File.Exists(filename)) return filename;

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string p1 = Path.Combine(baseDir, "Resources", "Doctors", filename);
            if (File.Exists(p1)) return p1;

            string p2 = Path.Combine(baseDir, @"..\..\..\Resources\Doctors", filename);
            if (File.Exists(p2)) return Path.GetFullPath(p2);

            return null;
        }
    }
}

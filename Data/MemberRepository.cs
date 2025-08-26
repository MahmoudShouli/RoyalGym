// Data/MemberRepository.cs
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using RoyalGym.Domain;

namespace RoyalGym.Data
{
    public class MemberRepository : IMemberRepository
    {
        private readonly string _connStr;

        public MemberRepository(string dbPath = "RoyalGym.db")
        {
            _connStr = $"Data Source={dbPath};Version=3;";
        }

        public void EnsureCreated()
        {
            using (var conn = new SQLiteConnection(_connStr))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Members (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName TEXT NOT NULL,
    StartDate TEXT NOT NULL,
    EndDate TEXT NOT NULL,
    FingerprintTemplate BLOB NOT NULL
);";
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public IEnumerable<Member> GetAll()
        {
            var list = new List<Member>();
            using (var conn = new SQLiteConnection(_connStr))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT Id, FullName, StartDate, EndDate, FingerprintTemplate FROM Members ORDER BY FullName;";
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(ReadMember(r));
                        }
                    }
                }
            }
            return list;
        }

        public IEnumerable<Member> SearchByName(string query)
        {
            var list = new List<Member>();
            using (var conn = new SQLiteConnection(_connStr))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT Id, FullName, StartDate, EndDate, FingerprintTemplate FROM Members WHERE FullName LIKE @q ORDER BY FullName;";
                    cmd.Parameters.Add(new SQLiteParameter("@q", $"%{query}%"));
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(ReadMember(r));
                        }
                    }
                }
            }
            return list;
        }

        public int Insert(Member m)
        {
            using (var conn = new SQLiteConnection(_connStr))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
INSERT INTO Members(FullName, StartDate, EndDate, FingerprintTemplate)
VALUES(@n, @s, @e, @t);
SELECT last_insert_rowid();";
                    cmd.Parameters.Add(new SQLiteParameter("@n", m.FullName));
                    cmd.Parameters.Add(new SQLiteParameter("@s", m.StartDate.ToString("yyyy-MM-dd")));
                    cmd.Parameters.Add(new SQLiteParameter("@e", m.EndDate.ToString("yyyy-MM-dd")));
                    cmd.Parameters.Add(new SQLiteParameter("@t", m.FingerprintTemplate));
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public void Update(Member m)
        {
            using (var conn = new SQLiteConnection(_connStr))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
UPDATE Members SET FullName=@n, StartDate=@s, EndDate=@e, FingerprintTemplate=@t
WHERE Id=@id;";
                    cmd.Parameters.Add(new SQLiteParameter("@n", m.FullName));
                    cmd.Parameters.Add(new SQLiteParameter("@s", m.StartDate.ToString("yyyy-MM-dd")));
                    cmd.Parameters.Add(new SQLiteParameter("@e", m.EndDate.ToString("yyyy-MM-dd")));
                    cmd.Parameters.Add(new SQLiteParameter("@t", m.FingerprintTemplate));
                    cmd.Parameters.Add(new SQLiteParameter("@id", m.Id));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static Member ReadMember(IDataRecord r)
        {
            return new Member
            {
                Id = r.GetInt32(0),
                FullName = r.GetString(1),
                StartDate = DateTime.Parse(r.GetString(2)),
                EndDate = DateTime.Parse(r.GetString(3)),
                FingerprintTemplate = (byte[])r[4]
            };
        }
    }
}

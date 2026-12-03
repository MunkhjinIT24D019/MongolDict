using Microsoft.Data.Sqlite;
using System.Data;

namespace MongolDict;

public static class Db
{
    // Program Files дотор бичих эрхгүй тул хэрэглэгчийн хавтас ашиглана
    static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MongolDict");
    static readonly string ConnStr = "Data Source=" + Path.Combine(Folder, "toli.db");

    static SqliteConnection Open()
    {
        var c = new SqliteConnection(ConnStr);
        c.Open();
        return c;
    }

    static void Run(string sql, params (string, object)[] p)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = sql;
        foreach (var (k, v) in p) cmd.Parameters.AddWithValue(k, v);
        cmd.ExecuteNonQuery();
    }

    public static void Init()
    {
        Directory.CreateDirectory(Folder);
        Run(@"CREATE TABLE IF NOT EXISTS Words(
                Id INTEGER PRIMARY KEY AUTOINCREMENT, En TEXT, Mn TEXT, Ru TEXT);");
        Run(@"CREATE TABLE IF NOT EXISTS Remembered(WordId INTEGER PRIMARY KEY);");

        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Words";
        if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
        {
            Add("book", "ном", "книга");
            Add("friend", "найз", "друг");
            Add("hello", "сайн уу", "привет");
            Add("house", "байшин", "дом");
            Add("water", "ус", "вода");
        }
    }

    public static DataTable Search(string text, string filter)
    {
        string where = filter switch
        {
            "Англи" => "En LIKE @t",
            "Монгол" => "Mn LIKE @t",
            "Орос" => "Ru LIKE @t",
            _ => "(En LIKE @t OR Mn LIKE @t OR Ru LIKE @t)"
        };
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = $@"SELECT ROW_NUMBER() OVER (ORDER BY Id) AS No, Id, En, Mn, Ru
                             FROM Words WHERE {where} ORDER BY Id";
        cmd.Parameters.AddWithValue("@t", "%" + text + "%");
        var dt = new DataTable();
        dt.Load(cmd.ExecuteReader());
        return dt;
    }

    public static DataTable GetRemembered()
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = @"SELECT w.Id, w.En || ' - ' || w.Mn || ' - ' || w.Ru AS Text
                            FROM Remembered r JOIN Words w ON w.Id = r.WordId";
        var dt = new DataTable();
        dt.Load(cmd.ExecuteReader());
        return dt;
    }

    public static void Add(string en, string mn, string ru) =>
        Run("INSERT INTO Words(En,Mn,Ru) VALUES(@e,@m,@r)", ("@e", en), ("@m", mn), ("@r", ru));

    public static void Update(int id, string en, string mn, string ru) =>
        Run("UPDATE Words SET En=@e, Mn=@m, Ru=@r WHERE Id=@i",
            ("@e", en), ("@m", mn), ("@r", ru), ("@i", id));

    public static void Delete(int id)
    {
        Run("DELETE FROM Remembered WHERE WordId=@i", ("@i", id));
        Run("DELETE FROM Words WHERE Id=@i", ("@i", id));
    }

    public static void Remember(int id) =>
        Run("INSERT OR IGNORE INTO Remembered(WordId) VALUES(@i)", ("@i", id));
}
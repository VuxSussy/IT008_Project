using System.Data;
using Microsoft.Data.SqlClient;

namespace FlashcardsApp;

internal static class BannerStore
{
    private const string SelectBanner = """
        SELECT Id, Title, Description, ActionText, Destination, Artwork, IsPublished
        FROM dbo.OverviewBanners
        """ + " ";

    public static OverviewBanner? GetPublished() => ReadBanner(null);

    public static OverviewBanner? Get(int id)
    {
        RequireAdmin();
        return ReadBanner(id);
    }

    private static OverviewBanner? ReadBanner(int? id)
    {
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand(SelectBanner + (id.HasValue ? "WHERE Id = @id" : "WHERE IsPublished = 1"), conn);
        if (id.HasValue) cmd.Parameters.Add("@id", SqlDbType.Int).Value = id.Value;
        conn.Open();
        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;

        return new OverviewBanner(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3),
            (BannerDestination)reader.GetByte(4), reader.IsDBNull(5) ? null : reader.GetFieldValue<byte[]>(5),
            reader.GetBoolean(6));
    }

    public static List<BannerSummary> GetAll()
    {
        RequireAdmin();
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("""
            SELECT Id, Title, IsPublished FROM dbo.OverviewBanners
            ORDER BY IsPublished DESC, Id DESC
            """, conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        var banners = new List<BannerSummary>();
        while (reader.Read())
            banners.Add(new BannerSummary(reader.GetInt32(0), reader.GetString(1), reader.GetBoolean(2)));
        return banners;
    }

    public static int Save(OverviewBanner banner)
    {
        RequireAdmin();
        using var conn = new SqlConnection(Database.ConnectionString);
        conn.Open();
        using var transaction = conn.BeginTransaction(IsolationLevel.Serializable);

        if (banner.IsPublished)
        {
            using var archive = new SqlCommand("""
                UPDATE dbo.OverviewBanners SET IsPublished = 0 WHERE IsPublished = 1 AND Id <> @id
                """, conn, transaction);
            archive.Parameters.Add("@id", SqlDbType.Int).Value = banner.Id;
            archive.ExecuteNonQuery();
        }

        using var cmd = new SqlCommand(banner.Id == 0 ? """
            INSERT INTO dbo.OverviewBanners (Title, Description, ActionText, Destination, Artwork, IsPublished)
            OUTPUT INSERTED.Id VALUES (@title, @description, @action, @destination, @artwork, @published)
            """ : """
            UPDATE dbo.OverviewBanners SET Title = @title, Description = @description, ActionText = @action,
                Destination = @destination, Artwork = @artwork, IsPublished = @published
            OUTPUT INSERTED.Id WHERE Id = @id
            """, conn, transaction);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = banner.Id;
        cmd.Parameters.Add("@title", SqlDbType.NVarChar, 80).Value = banner.Title;
        cmd.Parameters.Add("@description", SqlDbType.NVarChar, 180).Value = banner.Description;
        cmd.Parameters.Add("@action", SqlDbType.NVarChar, 24).Value = banner.ActionText;
        cmd.Parameters.Add("@destination", SqlDbType.TinyInt).Value = (byte)banner.Destination;
        cmd.Parameters.Add("@artwork", SqlDbType.VarBinary, -1).Value = (object?)banner.Artwork ?? DBNull.Value;
        cmd.Parameters.Add("@published", SqlDbType.Bit).Value = banner.IsPublished;

        if (cmd.ExecuteScalar() is not int id)
            throw new InvalidOperationException("Banner này đã được xóa. Hãy tải lại danh sách.");

        transaction.Commit();
        return id;
    }

    public static void Delete(int id)
    {
        RequireAdmin();
        using var conn = new SqlConnection(Database.ConnectionString);
        using var cmd = new SqlCommand("DELETE FROM dbo.OverviewBanners WHERE Id = @id", conn);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    private static void RequireAdmin()
    {
        if (Session.CurrentUser?.IsAdmin != true)
            throw new UnauthorizedAccessException("Chỉ tài khoản Admin được quản lý banner.");
    }
}

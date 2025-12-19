using MySql.Data.MySqlClient;
using System.Configuration;
using System.Data;

namespace location_de_voiture_.net.BackOffice.DataAccess
{
    public static class DataAccess
    {
        // Récupération sécurisée de la chaîne de connexion
        private static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString
            ?? throw new InvalidOperationException("La connection string 'loc_VoitutresDB' est introuvable.");

        // SELECT → retourne un DataTable
        public static DataTable GetDataTable(string query, MySqlParameter[]? parameters = null)
        {
            var dt = new DataTable();
            using var conn = new MySqlConnection(ConnectionString);
            using var cmd = new MySqlCommand(query, conn);
            if (parameters != null)
                cmd.Parameters.AddRange(parameters);
            using var adapter = new MySqlDataAdapter(cmd);
            adapter.Fill(dt);
            return dt;
        }

        // SELECT COUNT, SUM → retourne un scalar
        public static object? GetScalar(string query, MySqlParameter[]? parameters = null)
        {
            object? result;
            using var conn = new MySqlConnection(ConnectionString);
            using var cmd = new MySqlCommand(query, conn);
            if (parameters != null)
                cmd.Parameters.AddRange(parameters);
            conn.Open();
            result = cmd.ExecuteScalar();
            return result;
        }

        // INSERT / UPDATE / DELETE → retourne le nombre de lignes affectées
        public static int ExecuteNonQuery(string query, MySqlParameter[]? parameters = null)
        {
            int affected;
            using var conn = new MySqlConnection(ConnectionString);
            using var cmd = new MySqlCommand(query, conn);
            if (parameters != null)
                cmd.Parameters.AddRange(parameters);
            conn.Open();
            affected = cmd.ExecuteNonQuery();
            return affected;
        }

        // INSERT → retourne l'ID auto-incrémenté du dernier enregistrement inséré
        public static int ExecuteInsertAndGetId(string query, MySqlParameter[]? parameters = null)
        {
            using var conn = new MySqlConnection(ConnectionString);
            using var cmd = new MySqlCommand(query, conn);
            if (parameters != null)
                cmd.Parameters.AddRange(parameters);
            conn.Open();
            cmd.ExecuteNonQuery();

            // Récupérer le dernier ID inséré
            cmd.CommandText = "SELECT LAST_INSERT_ID()";
            object? result = cmd.ExecuteScalar();
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }
}


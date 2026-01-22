using System;
using System.Collections.Generic;
using System.Text;
using Npgsql;
using System.Data;

namespace WinFormsApp2
{
    public static class Db
    {
        public static string ConnString =
            "Host=localhost;Port=5432;Database=CourseW;Username=postgres;Password=admin";

        // Получить таблицу (SELECT)
        public static DataTable GetTable(string sql, params NpgsqlParameter[] parameters)
        {
            using var con = new NpgsqlConnection(ConnString);

            con.Open();

            using var cmd = new NpgsqlCommand(sql, con);
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            using var da = new NpgsqlDataAdapter(cmd);

            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // INSERT/UPDATE/DELETE
        public static int Execute(string sql, params NpgsqlParameter[] parameters)
        {
            using var con = new NpgsqlConnection(ConnString);
            con.Open();

            using var cmd = new NpgsqlCommand(sql, con);
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            return cmd.ExecuteNonQuery();
        }

        // Вернуть одно значение (например COUNT, MAX, Id)
        public static object ExecuteScalar(string sql, params NpgsqlParameter[] parameters)
        {
            using var con = new NpgsqlConnection(ConnString);
            con.Open();

            using var cmd = new NpgsqlCommand(sql, con);
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            return cmd.ExecuteScalar();
        }
    }
}

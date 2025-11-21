using Microsoft.Extensions.Configuration;

using System.Data;

using System.Data.SqlClient;

namespace VisualSoftechApi.Services

{

    public class DbHelper

    {

        private readonly string _conn;

        public DbHelper(IConfiguration config)

        {

            _conn = config.GetConnectionString("DefaultConnection");

        }

        public DataTable ExecuteDataTable(string sql, params SqlParameter[] prms)

        {

            DataTable dt = new();

            using (var con = new SqlConnection(_conn))

            using (var da = new SqlDataAdapter(sql, con))

            {

                if (prms != null) da.SelectCommand.Parameters.AddRange(prms);

                da.Fill(dt);

            }

            return dt;

        }

        public object ExecuteScalar(string sql, params SqlParameter[] prms)

        {

            using (var con = new SqlConnection(_conn))

            using (SqlCommand cmd = new(sql, con))

            {

                if (prms != null) cmd.Parameters.AddRange(prms);

                con.Open();

                return cmd.ExecuteScalar();

            }

        }

        public int ExecuteNonQuery(string sql, params SqlParameter[] prms)

        {

            using (var con = new SqlConnection(_conn))

            using (SqlCommand cmd = new(sql, con))

            {

                if (prms != null) cmd.Parameters.AddRange(prms);

                con.Open();

                return cmd.ExecuteNonQuery();

            }

        }

    }

}
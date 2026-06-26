using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Ekspedisi
{
    public class Koneksi
    {

        public static string StringKoneksi = @"Server=localhost\SQLEXPRESS;Database=EkspedisiProvinsiDb;Integrated Security=True;";


        public static SqlConnection GetConnection()
        {
            return new SqlConnection(StringKoneksi);

        }
    }
}

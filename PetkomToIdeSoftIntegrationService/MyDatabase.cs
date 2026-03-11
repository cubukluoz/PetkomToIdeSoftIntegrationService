using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetkomToIdeSoftIntegrationService
{
    public class MyDatabase
    {
        public MyDatabase()
        {
            if (Db.State == ConnectionState.Open)
                Db.Close();
        }

        //public static SqlConnection Db { get { return new SqlConnection(@"Server=85.105.155.107;Database=PETKOM_2021;User Id=sa;Password=123456;MultipleActiveResultSets=True"); } set { Db = value; } }


        public static SqlConnection Db { get { return new SqlConnection(@"Server=192.168.2.30,2618;Database=PETKOM_2025;User Id=sa;Password=PASSword@;MultipleActiveResultSets=True"); } set { Db = value; } }


        public static SqlConnection siteDb { get { return new SqlConnection(@"Data Source=37.148.208.27; Initial Catalog=beritan_market; uid=sa; pwd=petkom_users123.;MultipleActiveResultSets=False"); } set { siteDb = value; } }


        public static SqlConnection secDb { get { return new SqlConnection(@"Data Source=85.98.52.168,2618; Initial Catalog=SEC_2022; uid=sa; pwd=123456;MultipleActiveResultSets=False"); } set { siteDb = value; } }

    }
}

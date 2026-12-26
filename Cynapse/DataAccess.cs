using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cynapse
{
    internal class DataAccess
    {
        private SqlConnection sqlcon;

        public SqlConnection Sqlcon
        { get { return this.sqlcon; }
            set { this.sqlcon = value; }
        }

        private SqlCommand sqlcom;

        public SqlCommand Sqlcom
        { get { return this.sqlcom; }
            set { this.sqlcom = value; }
        }

        private SqlDataAdapter sda;

        public SqlDataAdapter Sda
        { get { return this.sda; }
            set { this.sda = value; }
        }

        private DataSet ds;

        public DataSet Ds
        {
            get { return this.ds; }
            set { this.ds = value; }
        }
        //REMOVE COMMENT AND ADD YOUR CONNECTION STRING

        public DataAccess()
        {
            this.Sqlcon = new SqlConnection (@"Data Source=DESKTOP-MP7PK8Q\SQLEXPKURO;Initial Catalog=CynapseDB;Persist Security Info=True;User ID=sa;Password=Server141;Encrypt=True;TrustServerCertificate=True");
            Sqlcon.Open();
        }

        private void SqlQuery(string query)
        {
            this.Sqlcom = new SqlCommand(query, this.Sqlcon);
        }

        public DataSet ExecuteQuery(string sql)
        {
            this.Sqlcom = new SqlCommand(sql, this.Sqlcon);
            this.Sda = new SqlDataAdapter(this.Sqlcom);
            this.Ds = new DataSet();
            this.Sda.Fill(this.Ds);
            return Ds;
        }

       public DataTable ExecutQueryTable(string sql)
        {
            this.Sqlcom = new SqlCommand(sql, this.Sqlcon);
            this.Sda = new SqlDataAdapter(this.Sqlcom);
            this.Ds = new DataSet();
            this.Sda.Fill(this.Ds);
            return Ds.Tables[0];
        }

        // Same method as above, but this one also takes one value for the SQL query.
        // Example: the value of @LoginName is passed safely through here.
        public DataTable ExecutQueryTable(string sql, SqlParameter parameter) // FIXED: CS1501 at Login.cs line 104 - no method took 2 values (sql + parameter), so this new method was added
        {
            this.Sqlcom = new SqlCommand(sql, this.Sqlcon);
            this.Sqlcom.Parameters.Add(parameter);
            this.Sda = new SqlDataAdapter(this.Sqlcom);
            this.Ds = new DataSet();
            this.Sda.Fill(this.Ds);
            return Ds.Tables[0];
        }

        public int ExecuteDmlQuery(string sql)
        {
            this.Sqlcom = new SqlCommand(sql, this.Sqlcon);
            int w = this.Sqlcom.ExecuteNonQuery();
            return w;
        }
    }
} 

using System;
using System.Collections.Generic;
using System.Configuration; // Reference: needed to read connection string dynamically from App.config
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
            // Read the connection string dynamically from App.config
            string connStr = ConfigurationManager.ConnectionStrings["CynapseDB"].ConnectionString;
            this.Sqlcon = new SqlConnection(connStr);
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

        public DataTable ExecutQueryTable(string sql, SqlParameter[] parameters)
        {
            this.Sqlcom = new SqlCommand(sql, this.Sqlcon);
            if (parameters != null)
            {
                this.Sqlcom.Parameters.AddRange(parameters);
            }
            this.Sda = new SqlDataAdapter(this.Sqlcom);
            this.Ds = new DataSet();
            this.Sda.Fill(this.Ds);
            return Ds.Tables[0];
        }

        public object ExecuteScalar(string sql)
        {
            this.Sqlcom = new SqlCommand(sql, this.Sqlcon);
            return this.Sqlcom.ExecuteScalar();
        }

        public int ExecuteDmlQuery(string sql)
        {
            this.Sqlcom = new SqlCommand(sql, this.Sqlcon);
            int w = this.Sqlcom.ExecuteNonQuery();
            return w;
        }

        // Same DML method (INSERT / UPDATE / DELETE), but safely passes SQL parameters
        public int ExecuteDmlQuery(string sql, SqlParameter[] parameters)
        {
            this.Sqlcom = new SqlCommand(sql, this.Sqlcon);
            if (parameters != null)
            {
                this.Sqlcom.Parameters.AddRange(parameters);
            }
            int w = this.Sqlcom.ExecuteNonQuery();
            return w;
        }
    }
} 

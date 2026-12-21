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

        /*public DataAccess()
        {
            this.Sqlcon = new SqlConnection (@"Data Source = Connection String to be added");
            Sqlcon.Open();
        }*/

        private void SqlQuery(string query)
        {
            this.Sqlcom = new SqlCommand(query, this.Sqlcon);
        }

        /*public DataSet ExecuteQuery(string X)
        {
            this.Sqlcom = new SqlCommand(sql, this.Sqlcon);
            this.Sda = new SqlDataAdapter(this.Sqlcom);
            this.Ds = new DataSet();
            this.Sda.Fill(this.Ds);
            return Ds;
        }*/

       /* public DataTable ExecutQueryTable()
        {
            this.Sqlcom = new SqlCommand(sqlcom, this.Sqlcon);
            this.Sda = new SqlDataAdapter(this.Sqlcom);
            this.Ds = new DataSet();
            this.Sda.Fill(this.Ds);
            return Ds.Tables[0];
        }

        public int ExecuteDmlQuery()
        {
            this.Sqlcom = new SqlCommand(sqlcom, this.Sqlcon);
            int w = this.Sqlcom.ExecuteNonQuery();
            return w;
        }*/
    }
} 

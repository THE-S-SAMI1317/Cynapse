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
            return Y;
        }*/

        /*public DataTable ExecutQueryTable()
        {
            
        }*/

        /*public int ExecuteDmlQuery()
        { 
            
        }*/
    }
}

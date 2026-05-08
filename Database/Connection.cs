using System.Data.SqlClient;

namespace EsemkaMart
{
    class Connection
    {
        public static SqlConnection conn =
            new SqlConnection(
                "Data Source=.;Initial Catalog=SMKMart;Integrated Security=True"
            );
    }
}
using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public class Database
{
    private SqlConnection con;

    public Database()
    {
        string constr = ConfigurationManager.ConnectionStrings["MileageDBConnection"].ConnectionString;
        con = new SqlConnection(constr);
    }

    public SqlConnection OpenConnection()
    {
        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        return con;
    }

    public void CloseConnection()
    {
        if (con.State == ConnectionState.Open)
        {
            con.Close();
        }
    }

    public DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
    {
        DataTable dt = new DataTable();
        try
        {
            OpenConnection();
            SqlCommand cmd = new SqlCommand(query, con);
            if (parameters != null)
            {
                cmd.Parameters.AddRange(parameters);
            }
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            CloseConnection();
        }
        return dt;
    }

    public int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
    {
        int rowsAffected = 0;
        try
        {
            OpenConnection();
            SqlCommand cmd = new SqlCommand(query, con);
            if (parameters != null)
            {
                cmd.Parameters.AddRange(parameters);
            }
            rowsAffected = cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            CloseConnection();
        }
        return rowsAffected;
    }

    public object ExecuteScalar(string query, SqlParameter[] parameters = null)
    {
        object result = null;
        try
        {
            OpenConnection();
            SqlCommand cmd = new SqlCommand(query, con);
            if (parameters != null)
            {
                cmd.Parameters.AddRange(parameters);
            }
            result = cmd.ExecuteScalar();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            CloseConnection();
        }
        return result;
    }
}
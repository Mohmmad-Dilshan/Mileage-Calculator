using System;
using System.Data;
using System.Data.SqlClient;

public class User
{
    public int UserId { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string VehicleType { get; set; }
    public DateTime CreatedDate { get; set; }

    private Database db = new Database();

    public bool Register()
    {
        string query = "INSERT INTO Users (FullName, Email, Password, VehicleType) VALUES (@FullName, @Email, @Password, @VehicleType)";
        SqlParameter[] parameters = {
            new SqlParameter("@FullName", FullName),
            new SqlParameter("@Email", Email),
            new SqlParameter("@Password", Password),
            new SqlParameter("@VehicleType", VehicleType)
        };

        int result = db.ExecuteNonQuery(query, parameters);
        return result > 0;
    }

    public bool Login()
    {
        string query = "SELECT UserId, FullName, VehicleType FROM Users WHERE Email = @Email AND Password = @Password";
        SqlParameter[] parameters = {
            new SqlParameter("@Email", Email),
            new SqlParameter("@Password", Password)
        };

        DataTable dt = db.ExecuteQuery(query, parameters);
        if (dt.Rows.Count > 0)
        {
            UserId = Convert.ToInt32(dt.Rows[0]["UserId"]);
            FullName = dt.Rows[0]["FullName"].ToString();
            VehicleType = dt.Rows[0]["VehicleType"].ToString();
            return true;
        }
        return false;
    }

    public bool EmailExists()
    {
        string query = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
        SqlParameter[] parameters = {
            new SqlParameter("@Email", Email)
        };

        int count = Convert.ToInt32(db.ExecuteScalar(query, parameters));
        return count > 0;
    }
}
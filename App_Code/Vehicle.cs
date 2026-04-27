using System;
using System.Data;
using System.Data.SqlClient;

public class Vehicle
{
    public int VehicleId { get; set; }
    public string VehicleType { get; set; }
    public string Model { get; set; }
    public decimal Mileage { get; set; }
    public string FuelType { get; set; }
    public string PriceRange { get; set; }

    private Database db = new Database();

    public DataTable GetAllVehicles()
    {
        string query = "SELECT * FROM Vehicles ORDER BY VehicleType, Model";
        return db.ExecuteQuery(query);
    }

    public DataTable GetVehiclesByType(string type)
    {
        string query = "SELECT * FROM Vehicles WHERE VehicleType = @VehicleType ORDER BY Model";
        SqlParameter[] parameters = {
            new SqlParameter("@VehicleType", type)
        };
        return db.ExecuteQuery(query, parameters);
    }

    public Vehicle GetVehicleById(int vehicleId)
    {
        string query = "SELECT * FROM Vehicles WHERE VehicleId = @VehicleId";
        SqlParameter[] parameters = {
            new SqlParameter("@VehicleId", vehicleId)
        };

        DataTable dt = db.ExecuteQuery(query, parameters);
        if (dt.Rows.Count > 0)
        {
            Vehicle vehicle = new Vehicle();
            vehicle.VehicleId = Convert.ToInt32(dt.Rows[0]["VehicleId"]);
            vehicle.VehicleType = dt.Rows[0]["VehicleType"].ToString();
            vehicle.Model = dt.Rows[0]["Model"].ToString();
            vehicle.Mileage = Convert.ToDecimal(dt.Rows[0]["Mileage"]);
            vehicle.FuelType = dt.Rows[0]["FuelType"].ToString();
            vehicle.PriceRange = dt.Rows[0]["PriceRange"].ToString();
            return vehicle;
        }
        return null;
    }
}
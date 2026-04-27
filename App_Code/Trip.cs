using System;
using System.Data;
using System.Data.SqlClient;

public class Trip
{
    public int TripId { get; set; }
    public int UserId { get; set; }
    public int VehicleId { get; set; }
    public decimal Distance { get; set; }
    public decimal FuelUsed { get; set; }
    public decimal FuelPrice { get; set; }
    public DateTime TripDate { get; set; }
    public string Purpose { get; set; }
    public decimal CalculatedMileage { get; set; }
    public decimal TotalCost { get; set; }
    public DateTime CreatedDate { get; set; }

    private Database db = new Database();

    public bool AddTrip()
    {
        string query = @"INSERT INTO Trips (UserId, VehicleId, Distance, FuelUsed, FuelPrice, TripDate, Purpose, CalculatedMileage, TotalCost) 
                         VALUES (@UserId, @VehicleId, @Distance, @FuelUsed, @FuelPrice, @TripDate, @Purpose, @CalculatedMileage, @TotalCost)";

        SqlParameter[] parameters = {
            new SqlParameter("@UserId", UserId),
            new SqlParameter("@VehicleId", VehicleId),
            new SqlParameter("@Distance", Distance),
            new SqlParameter("@FuelUsed", FuelUsed),
            new SqlParameter("@FuelPrice", FuelPrice),
            new SqlParameter("@TripDate", TripDate),
            new SqlParameter("@Purpose", Purpose),
            new SqlParameter("@CalculatedMileage", CalculatedMileage),
            new SqlParameter("@TotalCost", TotalCost)
        };

        int result = db.ExecuteNonQuery(query, parameters);
        return result > 0;
    }

    public DataTable GetUserTrips(int userId)
    {
        string query = @"SELECT t.*, v.Model, v.VehicleType 
                         FROM Trips t 
                         INNER JOIN Vehicles v ON t.VehicleId = v.VehicleId 
                         WHERE t.UserId = @UserId 
                         ORDER BY t.TripDate DESC, t.CreatedDate DESC";

        SqlParameter[] parameters = {
            new SqlParameter("@UserId", userId)
        };

        return db.ExecuteQuery(query, parameters);
    }

    public DataTable GetTripSummary(int userId)
    {
        string query = @"SELECT 
                         COUNT(*) as TotalTrips,
                         SUM(Distance) as TotalDistance,
                         SUM(FuelUsed) as TotalFuel,
                         AVG(CalculatedMileage) as AvgMileage,
                         SUM(TotalCost) as TotalCost
                         FROM Trips 
                         WHERE UserId = @UserId";

        SqlParameter[] parameters = {
            new SqlParameter("@UserId", userId)
        };

        return db.ExecuteQuery(query, parameters);
    }
}
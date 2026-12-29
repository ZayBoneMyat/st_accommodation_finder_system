using System.Data;
using Microsoft.Data.SqlClient;

SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder() {

    DataSource = ".",
    InitialCatalog = "StayNearDb",
    UserID = "sa",
    Password = "sasa@123",
    TrustServerCertificate = true };

string connectionString = builder.ConnectionString;

InputAgain:
Console.Write("Enter Location: ");
string location = Console.ReadLine()!;

Console.Write("Enter Maximum Monthly Rent: ");
decimal maxRent = Convert.ToDecimal(Console.ReadLine());

string query = @"SELECT p.PropertyID, p.PropertyName, l.LocationName, r.RoomTypeName,
u.UserName, p.MonthlyRent, p.AvailableRoom
FROM Properties p
INNER JOIN Locations l ON p.LocationID = l.LocationID
INNER JOIN RoomType r ON p.RoomTypeID = r.RoomTypeID
INNER JOIN Users u ON p.OwnerID = u.UserID
WHERE l.LocationName LIKE '%" + location + @"%'
AND p.MonthlyRent <= " + maxRent + @"
AND p.AvailableRoom > 0";

DataTable dataTable = new DataTable();
SqlConnection connection = new SqlConnection(connectionString);
connection.Open();
SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
adapter.Fill(dataTable);

connection.Close();

bool isFound = false;

foreach (DataRow row in dataTable.Select())
{
    isFound = true;
    Console.WriteLine("--------------------------");
    Console.WriteLine("Property ID: " + row["PropertyID"]);
    Console.WriteLine("Property Name: " + row["PropertyName"]);
    Console.WriteLine("Location: " + row["LocationName"]);
    Console.WriteLine("Room Type: " + row["RoomTypeName"]);
    Console.WriteLine("Owner: " + row["UserName"]);
    Console.WriteLine("Monthly Rent: " + row["MonthlyRent"]);
    Console.WriteLine("Available Room: " + row["AvailableRoom"]);
}

if (!isFound)
{
    Console.WriteLine("property is not found. Please try again.");
    Console.WriteLine();
    goto InputAgain;
}
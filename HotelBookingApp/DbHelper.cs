using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HotelBookingApp
{
    public class DbHelper
    {
        private string connectionString = @"Server=DESKTOP-1PVD7C5\MSSQLSERVER01;Database=HotelBooking;Integrated Security=True;TrustServerCertificate=True;";

        public bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    MessageBox.Show("Подключение к базе данных успешно!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}\n\nПроверьте строку подключения!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public DataTable GetAllRooms()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            r.RoomNumber,
                            rc.CategoryName,
                            rc.PricePerNight,
                            rc.Capacity
                        FROM Rooms r
                        JOIN RoomCategories rc ON r.CategoryID = rc.CategoryID
                        ORDER BY r.RoomNumber";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки номеров: {ex.Message}", "Ошибка");
            }
            return dt;
        }

        public DataTable GetAvailableRooms(DateTime checkIn, DateTime checkOut)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            r.RoomNumber,
                            rc.CategoryName,
                            rc.PricePerNight,
                            rc.Capacity
                        FROM Rooms r
                        JOIN RoomCategories rc ON r.CategoryID = rc.CategoryID
                        WHERE r.RoomID NOT IN (
                            SELECT RoomID FROM Bookings 
                            WHERE Status = 'Active' 
                            AND CheckInDate < @checkOut 
                            AND CheckOutDate > @checkIn
                        )
                        ORDER BY r.RoomNumber";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@checkIn", checkIn);
                    cmd.Parameters.AddWithValue("@checkOut", checkOut);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
            return dt;
        }

        public DataTable GetRoomsByCategory(string categoryName)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            r.RoomNumber,
                            rc.CategoryName,
                            rc.PricePerNight,
                            rc.Capacity
                        FROM Rooms r
                        JOIN RoomCategories rc ON r.CategoryID = rc.CategoryID
                        WHERE rc.CategoryName = @category
                        ORDER BY r.RoomNumber";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@category", categoryName);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
            return dt;
        }
    }
}
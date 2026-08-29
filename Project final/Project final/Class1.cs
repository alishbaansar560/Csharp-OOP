using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Project_final.CustomerRecord;


namespace Project_final
{
    public static class SharedData
    {
        public static List<string> Users = new List<string> { "admin", "cashier" };

        public static List<CustomerRecord> Customers = new List<CustomerRecord>();
        public static List<ProductRecord> Products = new List<ProductRecord>();
    }




    public class CustomerRecord
    {
        public int CustomerId { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime Date { get; set; }
    }

    public class ProductRecord
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Status { get; set; }
    
    private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                using (var con = Database.GetConnection())
                {
                    con.Open();
                    MessageBox.Show("Database connected successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection failed: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    } }
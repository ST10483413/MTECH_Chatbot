using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace mtech_Chatbot
{
    public class tasks
    {
        // Make sure the instance name (localdb)\progdb is correct.
        // If you used the default LocalDB, change it to (localdb)\MSSQLLocalDB.
        private string connection = @"Data source=(localdb)\progdb;Database=Progtask";

        public void CreateTableIfNotExists()
        {
            string createTableQuery = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='final_tasks' AND xtype='U')
                BEGIN
                    CREATE TABLE final_tasks (
                        task_id INT IDENTITY(1,1) PRIMARY KEY,
                        task_name NVARCHAR(100) NOT NULL,
                        task_description NVARCHAR(255),
                        task_dueDate NVARCHAR(50),
                        task_status NVARCHAR(20)
                    )
                END";

            using (SqlConnection connect = new SqlConnection(connection))
            {
                try
                {
                    connect.Open();
                    using (SqlCommand cmd = new SqlCommand(createTableQuery, connect))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception error)
                {
                    MessageBox.Show("Error creating table: " + error.Message);
                }
            }
        }

        public void test_connection()
        {
            using (SqlConnection connect = new SqlConnection(connection))
            {
                try
                {
                    connect.Open();
                    MessageBox.Show("Connected successfully.");
                }
                catch (Exception error)
                {
                    MessageBox.Show("Connection failed: " + error.Message);
                }
            }
        }

        public void insert_task(string name, string description, string dueDate, string status)
        {
            // Changed table name to final_tasks
            string query = "INSERT INTO final_tasks (task_name, task_description, task_dueDate, task_status) VALUES (@name, @desc, @due, @status)";

            using (SqlConnection connects = new SqlConnection(connection))
            {
                try
                {
                    connects.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connects))
                    {
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@desc", description);
                        cmd.Parameters.AddWithValue("@due", dueDate);
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception error)
                {
                    MessageBox.Show("Error inserting task: " + error.Message);
                }
            }
        }

        public void load_tasks(ListView view_task)
        {
            view_task.Items.Clear();
            string query = "SELECT * FROM final_tasks;";   // Changed table

            using (SqlConnection connects = new SqlConnection(connection))
            {
                try
                {
                    connects.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connects))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        bool data_found = false;
                        while (reader.Read())
                        {
                            data_found = true;

                            string task_id = reader["task_id"].ToString();
                            string task_name = reader["task_name"].ToString();
                            string task_description = reader["task_description"].ToString();
                            string task_dueDate = reader["task_dueDate"].ToString();
                            string task_status = reader["task_status"].ToString();

                            string display = $"{task_id} {task_name} with {task_description} due on {task_dueDate} and is {task_status}";

                            ListViewItem item = new ListViewItem
                            {
                                Content = display,
                                Tag = task_id   // store real ID for later retrieval
                            };
                            view_task.Items.Add(item);
                        }
                        if (!data_found)
                        {
                            view_task.Items.Add("No tasks found.");
                        }
                    }
                }
                catch (Exception error)
                {
                    MessageBox.Show("Error loading tasks: " + error.Message);
                }
            }
        }

        public void update_taskStatus(int id)
        {
            string query = "UPDATE final_tasks SET task_status = 'done' WHERE task_id = @id";   // Changed table

            using (SqlConnection connects = new SqlConnection(connection))
            {
                try
                {
                    connects.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connects))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception error)
                {
                    MessageBox.Show("Error updating task: " + error.Message);
                }
            }
        }

        public void delete_task(int id)
        {
            string query = "DELETE FROM final_tasks WHERE task_id = @id";   // Changed table

            using (SqlConnection connects = new SqlConnection(connection))
            {
                try
                {
                    connects.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connects))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception error)
                {
                    MessageBox.Show("Error deleting task: " + error.Message);
                }
            }
        }
    }
}
using Middleware.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Text;
using System.Xml;
using uPLibrary.Networking.M2Mqtt;
using uPLibrary.Networking.M2Mqtt.Messages;

namespace Middleware.Handler
{
    public class RecordHandler
    {
        static string connStr = Properties.Settings.Default.connStr;

        // Método para inserir um registro no banco de dados
        public static int PostToDatabase(Record record, string application_name, string container_name, string name)
        {
            int idInserted = -1;

            try
            {
                Console.WriteLine("Starting database insertion...");

                // Parse XML content
                // Parse o conteúdo XML
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(record.Content);

                using (SqlConnection connection = new SqlConnection(connStr))
                {
                    string insertCmd = "INSERT INTO Record (name, content, creation_datetime, parent) VALUES (@name, @content, @creation_datetime, @parent)";
                    using (SqlCommand command = new SqlCommand(insertCmd, connection))
                    {
                        string content = doc.SelectSingleNode("//content").InnerText;
                        command.Parameters.AddWithValue("@name", name);
                        command.Parameters.AddWithValue("@content", content);
                        command.Parameters.AddWithValue("@creation_datetime", DateTime.Now);

                        Models.Containers container = ContainerHandler.GetContainerInDatabase(application_name, container_name);
                        if (container == null)
                        {
                            throw new Exception($"No container named {container_name} in application {application_name}");
                        }

                        command.Parameters.AddWithValue("@parent", container.Id);
                        connection.Open();

                        int rowsInserted = command.ExecuteNonQuery();
                        if (rowsInserted == 1)
                        {
                            Record newRecord = GetLastInsertedInDatabaseByContainer(container.Id);
                            if (newRecord != null)
                            {
                                idInserted = newRecord.Id;
                                Console.WriteLine("Record inserted successfully.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in PostToDatabase: {ex.Message}");
            }

            return idInserted;
        }



        // Método para buscar o último registro inserido em um container
        public static Record GetLastInsertedInDatabaseByContainer(int container_id)
        {
            Console.WriteLine($"Retrieving last record for container ID: {container_id}");
            using (SqlConnection connection = new SqlConnection(connStr))
            {
                string searchCmd = "SELECT TOP 1 * FROM Record WHERE Parent = @parent ORDER BY Id DESC";

                using (SqlCommand cmdSelect = new SqlCommand(searchCmd, connection))
                {
                    cmdSelect.Parameters.AddWithValue("@parent", container_id);
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = cmdSelect.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Console.WriteLine("Record found in database.");
                                return new Record
                                {
                                    Id = (int)reader["Id"],
                                    Content = (string)reader["content"],
                                    Creation_dt = (DateTime)reader["creation_datetime"],
                                    Parent = (int)reader["parent"]
                                };
                            }
                            else
                            {
                                Console.WriteLine("No record found.");
                                return null;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error retrieving last inserted record: {ex.Message}");
                        return null;
                    }
                }
            }
        }



        // Método para buscar um registro específico do banco de dados
        public static Record GetRecordFromDatabase(string application_name, string container_name, int record_id)
        {
            // Establish database connection
            using (SqlConnection connection = new SqlConnection(connStr))
            {
                // Find Application
                Application application = ApplicationHandler.GetApplicationFromDatabase(application_name);

                if (application == null)
                {
                    return null;
                }

                // Find Container 
                Models.Containers container = ContainerHandler.GetContainerInDatabase(application.Name, container_name);

                if (container == null)
                {
                    return null;
                }

                // Set up the command to search for the object by name
                string searchCommand = "SELECT * FROM Record WHERE Id = @Id and Parent = @Parent";
                using (SqlCommand command = new SqlCommand(searchCommand, connection))
                {
                    // Add parameters for data ID and container ID
                    command.Parameters.AddWithValue("@Id", record_id);
                    command.Parameters.AddWithValue("@Parent", container.Id);

                    try
                    {
                        // Open the database connection and execute the search command
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();

                        // Check if the object was found
                        if (reader.Read())
                        {
                            // Create a new object using the data from the database
                            Record record = new Record
                            {
                                Id = (int)reader["id"],
                                Name = (string)reader["name"],
                                Content = (string)reader["content"],
                                Creation_dt = (DateTime)reader["creation_datetime"],
                                Parent = (int)reader["parent"]
                            };
                            return record;
                        }
                        else
                        {
                            // Return null if the object was not found
                            return null;
                        }
                    }
                    catch (SqlException ex)
                    {
                        // Handle SQL exceptions
                        Console.WriteLine($"Error retrieving Data from the database: {ex.Message}");
                        throw new Exception("Error retrieving Data from the database.", ex);
                    }
                }
            }
        }

        // Método para deletar um registro do banco de dados
        public static void DeleteFromDatabase(string application_name, string container_name, string record_name)
        {
            // Find the record
            Record obj = GetRecordByName(application_name, container_name, record_name);
            if (obj == null)
            {
                throw new Exception("Record Not Found");
            }


            using (SqlConnection connection = new SqlConnection(connStr))
            {
                // Set up the command to delete object from the database
                string deleteCommand = "DELETE FROM Record WHERE name = @Name";
                using (SqlCommand command = new SqlCommand(deleteCommand, connection))
                {
                    // Add parameter for record name
                    command.Parameters.AddWithValue("@Name", record_name);

                    try
                    {
                        // Open the database connection
                        connection.Open();

                        // Execute the SQL delete command
                        command.ExecuteNonQuery();
                    }
                    catch (SqlException ex)
                    {
                        // Handle SQL exceptions
                        Console.WriteLine($"Error deleting Data from the database: {ex.Message}");
                        throw new Exception("Error deleting Data from the database.", ex);
                    }
                }
            }
        }

        // Método para buscar todos os registros de um container
        public static List<Record> GetAllRecordFromContainer(string application_name, string container_name)
        {
            // Creates a list for all record entries
            List<Record> recordList = new List<Record>();
            
            using (SqlConnection connection = new SqlConnection(connStr))
            {
                //Checks if container exists
                Models.Containers container = ContainerHandler.GetContainerInDatabase(application_name, container_name);

                if (container == null)
                {
                    throw new Exception($"No container named {container_name} in application {application_name}");
                }
                //Gets all Record from container
                string searchCommand = "SELECT * FROM Record WHERE Parent = @Parent";
                using (SqlCommand command = new SqlCommand(searchCommand, connection))
                {
                    command.Parameters.AddWithValue("@Parent", container.Id);

                    try
                    {
                        //Opens connection and executes the querry
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        //Reads each data entrie
                        while (reader.Read())
                        {
                            Record Record = new Record
                            {
                                Id = (int)reader["id"],
                                Name = (string)reader["name"],
                                Content = (string)reader["content"],
                                Creation_dt = (DateTime)reader["creation_datetime"],
                                Parent = (int)reader["parent"]
                            };
                            //Add the entrie to the list
                            recordList.Add(Record);
                        }
                    }
                    catch (SqlException ex)
                    {
                        Console.WriteLine($"Error retrieving Data from the database: {ex.Message}");
                        throw new Exception("Error retrieving Data from the database.", ex);
                    }
                }
            }

            return recordList;
        }

        // Método para buscar um registro pelo nome
        public static Record GetRecordByName(string application_name, string container_name, string record_name)
        {
            // Establish database connection
            using (SqlConnection connection = new SqlConnection(connStr))
            {
                // Find Application
                Application application = ApplicationHandler.GetApplicationFromDatabase(application_name);

                if (application == null)
                {
                    return null;
                }

                // Find Container
                Models.Containers container = ContainerHandler.GetContainerInDatabase(application.Name, container_name);

                if (container == null)
                {
                    return null;
                }

                // Define the SQL select command to retrieve the data record by name and container ID
                string searchCommand = "SELECT * FROM Record WHERE name = @name and Parent = @Parent";

                // Create SqlCommand with parameters
                using (SqlCommand command = new SqlCommand(searchCommand, connection))
                {
                    command.Parameters.AddWithValue("@name", record_name);
                    command.Parameters.AddWithValue("@Parent", container.Id);

                    try
                    {
                        connection.Open();
                        // Execute the SQL select command
                        using (SqlDataReader reader = command.ExecuteReader())
                        {

                            if (reader.Read())
                            {
                                // Create a new Data object using the data from the database
                                Record record = new Record
                                {
                                    Id = (int)reader["id"],
                                    Name = (string)reader["name"],
                                    Content = (string)reader["content"],
                                    Creation_dt = (DateTime)reader["creation_datetime"],
                                    Parent = (int)reader["parent"]
                                };
                                return record;
                            }
                            else
                            {
                                return null;
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        // Handle SQL exceptions
                        Console.WriteLine($"Error retrieving object from the database: {ex.Message}");
                        throw new Exception("Error retrieving object from the database.", ex);
                    }
                }
            }
        }


        // Método para publicar dados no Mosquitto
        public static void PublishDataToMosquitto(string application_name, string container_name, Record record, string eventMqt)
        {
            try
            {
                Console.WriteLine("Attempting to connect to Mosquitto broker...");

                // Crie o cliente MQTT com o IP correto do broker
                MqttClient mcClient = new MqttClient("127.0.0.1"); // Altere para o IP correto do Mosquitto (ex.: 192.168.1.2)
                mcClient.Connect(Guid.NewGuid().ToString()); // Use um GUID como client ID

                if (!mcClient.IsConnected)
                {
                    Console.WriteLine("Error: Unable to connect to MQTT broker.");
                    return;
                }

                Console.WriteLine("Connected to Mosquitto broker successfully.");

                // Configure o tópico e a mensagem a serem enviados
                string topic = $"{application_name}/{container_name}";
                string message = $"{eventMqt};{record.Content}";

                Console.WriteLine($"Publishing message '{message}' to topic '{topic}'...");

                // Publica a mensagem no tópico
                mcClient.Publish(topic, Encoding.UTF8.GetBytes(message), MqttMsgBase.QOS_LEVEL_AT_MOST_ONCE, false);

                Console.WriteLine("Message published to Mosquitto.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error publishing to Mosquitto: {ex.Message}");
            }
        }






    }
}

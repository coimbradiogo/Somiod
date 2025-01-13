using Middleware.Models;
using System;
using System.Data.SqlClient;

namespace Middleware.Handler
{
    public class NotificationHandler
    {
        static string connectionString = Properties.Settings.Default.connStr;

        // Método para inserir uma notificação no banco de dados
        public static int PostToDatabase(string application_name, string container_name, Notification notification)
        {
            // Attributes to send to the DB
            // Prepara o nome da notificação e a data atual
            string notificationName = notification.Name.Replace(" ", "-");
            DateTime date = DateTime.Now;

            // Valida o evento fornecido
            if (notification.Event != "creation" && notification.Event != "deletion" && notification.Event != "creation and deletion")
            {
                throw new Exception("Event must be 'creation', 'deletion' or 'creation and deletion'");
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Remove Spaces from Name and Add "-"
                // Formata o nome da notificação
                notificationName = notificationName.Replace(" ", "-");

                // Gera um nome único caso a notificação já exista
                if (GetNotificationFromDatabase(application_name, container_name, notificationName) != null)
                {
                    string baseName = "notification";
                    notificationName = $"{baseName}_{DateTime.Now.Ticks}".Replace(" ", "_");
                }
                // Comando SQL para inserir a notificação
                string insertCmd = "INSERT INTO Notification (name, creation_datetime, parent, event, endpoint, enabled) VALUES  (@name, @date, @parent, @event, @endpoint, @enabled)";

                using (SqlCommand command = new SqlCommand(insertCmd, connection))
                {
                    // Verifica se o container existe
                    Containers container = ContainerHandler.GetContainerInDatabase(application_name, container_name);
                    if (container == null)
                    {
                        throw new Exception($"Container '{container_name}' from Application '{application_name}' does not exist.");
                    }

                    Console.WriteLine($"Container found: {container.Id}");

                    // Add the parameters for the object's name and value
                    // Adiciona os parâmetros ao comando SQL
                    command.Parameters.AddWithValue("@name", notificationName);
                    command.Parameters.AddWithValue("@date", date);
                    command.Parameters.AddWithValue("@parent", container.Id);
                    command.Parameters.AddWithValue("@event", notification.Event);
                    command.Parameters.AddWithValue("@endpoint", notification.Endpoint);
                    command.Parameters.AddWithValue("@enabled", notification.Enabled);

                    try
                    {
                        // Open the database connection and execute the insert command
                        // Abre a conexão com o banco de dados
                        connection.Open();
                        // Executa o comando SQL
                        return command.ExecuteNonQuery();
                    }
                    catch (SqlException ex)
                    {
                        // Handle any errors that may have occurred
                        Console.WriteLine("Error inserting object into the database: " + ex.Message);
                        throw new Exception("Error inserting object into the database.", ex);
                    }
                }
            }
        }


        // Método para deletar uma notificação do banco de dados
        public static void DeleteFromDatabase(string application_name, string container_name, string notification_name)
        {
            // Find the notification
            // Busca a notificação no banco de dados
            Notification notification = GetNotificationFromDatabase(application_name, container_name, notification_name);
            if (notification == null)
            {
                throw new Exception("Notification not found");
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Set up the command to delete object from the database
                // Comando SQL para deletar a notificação
                string deleteCommand = "DELETE FROM Notification WHERE Id = @id AND Parent = @parent";
                using (SqlCommand command = new SqlCommand(deleteCommand, connection))
                {
                    // Add the parameters for the object's Id and Parent
                    command.Parameters.AddWithValue("@id", notification.Id);
                    command.Parameters.AddWithValue("@parent", notification.Parent);

                    try
                    {
                        // Open the database connection and execute the delete command
                        // Abre a conexão com o banco de dados
                        connection.Open();
                        // Executa o comando SQL
                        command.ExecuteNonQuery();
                    }
                    catch (SqlException ex)
                    {
                        // Handle any errors that may have occurred
                        Console.WriteLine("Error deleting object from the database: " + ex.Message);
                        throw new Exception("Error deleting object from the database.", ex);
                    }
                }
            }
        }

        // Método para buscar uma notificação no banco de dados
        public static Notification GetNotificationFromDatabase(string application_name, string container_name, string notification_name)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Finds Container  
                // Busca o container associado à notificação
                Containers container = ContainerHandler.GetContainerInDatabase(application_name, container_name);
                if (container == null)
                {
                    return null;
                }

                // Set up the command to search for the object by name
                // Comando SQL para buscar a notificação
                string searchCommand = "SELECT * FROM Notification WHERE Name = @Name and Parent = @Parent";
                using (SqlCommand command = new SqlCommand(searchCommand, connection))
                {
                    command.Parameters.AddWithValue("@Name", notification_name);
                    command.Parameters.AddWithValue("@Parent", container.Id);

                    try
                    {
                        // Open the database connection and execute the search command
                        // Abre a conexão com o banco de dados
                        connection.Open();
                        // Executa o comando SQL
                        SqlDataReader reader = command.ExecuteReader();

                        // Check if the object was found
                        if (reader.Read())
                        {
                            // Create a new object using the data from the database
                            // Retorna a notificação encontrada
                            return new Notification
                            {
                                Id = (int)reader["id"],
                                Name = (string)reader["name"],
                                Creation_datetime = (DateTime)reader["creation_datetime"],
                                Parent = (int)reader["Parent"],
                                Event = (string)reader["Event"],
                                Endpoint = (string)reader["Endpoint"]
                            };
                        }
                        else
                        {
                            // Return null if the object was not found
                            // Retorna null se não encontrar a notificação
                            return null;
                        }
                    }
                    catch (SqlException ex)
                    {
                        // Handle any errors that may have occurred
                        Console.WriteLine("Error retrieving object from the database: " + ex.Message);
                        throw new Exception("Error retrieving object from the database.", ex);
                    }
                }
            }
        }
    }
}

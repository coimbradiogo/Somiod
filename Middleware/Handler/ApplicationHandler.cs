using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Middleware.Models;

namespace Middleware.Handler
{
    public class ApplicationHandler
    {
        static string connStr = Properties.Settings.Default.connStr;

        // Método para buscar todas as aplicações no banco de dados
        public static List<Application> GetAllApplications()
        {
            // Cria uma lista para armazenar as aplicações
            List<Application> listOfApps = new List<Application>();
            string queryString = "SELECT * FROM Application";

            //Creating connection to DB 
            using (SqlConnection connection = new SqlConnection(connStr))
            using (SqlCommand command = new SqlCommand(queryString, connection))
            {
                try
                {
                    // Abre a conexão com o banco de dados
                    connection.Open();
                    //Instacing reader
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        // Lê os dados da tabela e adiciona à lista
                        while (reader.Read())
                        {
                            Application app = new Application
                            {
                                Id = (int)reader["id"],
                                Name = (string)reader["name"],
                                Creation_dt = (DateTime)reader["creation_datetime"],
                                Res_type = "application"
                            };
                            listOfApps.Add(app);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new ApplicationException("Error retrieving application from the database.", ex);
                }
            }
            // Retorna a lista de aplicações
            return listOfApps;
        }

        // Método para buscar uma aplicação específica pelo nome
        public static Application GetApplicationFromDatabase(string name)
        {
            //Creating SQL querry string
            string queryString = "SELECT * FROM Application WHERE name = @name";
            //Creating the connection to SQL DB
            using (SqlConnection connection = new SqlConnection(connStr))
            using (SqlCommand command = new SqlCommand(queryString, connection))
            {
                // Adiciona o parâmetro
                command.Parameters.AddWithValue("@name", name);
                try
                {
                    // Abre a conexão com o banco de dados
                    connection.Open();
                    //Instances reader
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        //Start reading the application data and adds it to the 'new' app and returns it
                        if (reader.Read())
                        {
                            Application app = new Application
                            {
                                Id = (int)reader["id"],
                                Name = (string)reader["name"],
                                Creation_dt = (DateTime)reader["creation_datetime"],
                                Res_type = "application"
                            };
                            return app;
                        }
                        else
                        {
                            // Retorna null se a aplicação não for encontrada
                            return null;
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new ApplicationException("Error retrieving application from the database.", ex);
                }
            }
        }

        // Método para inserir uma nova aplicação no banco de dados
        public static Application PostToDatabase(Application application)
        {
            //Replace empty spaces

            string newApplicationName;

            // Verifica se a aplicação já existe ou se o nome é nulo
            if ( application.Name == null || GetApplicationFromDatabase(application.Name) != null)
            {
                string baseName = "application";
                string uniqueName = $"{baseName}_{DateTime.Now.Ticks}";
                newApplicationName = uniqueName.Replace(" ", "_");
            }
            else
            {
                newApplicationName = application.Name.Replace(" ", "_");
            }
            //Create SQL connection to DB and creates a SQL querry string
            using (SqlConnection connection = new SqlConnection(connStr))
            using (SqlCommand command = new SqlCommand("INSERT INTO Application VALUES (@name, @creation_datetime)", connection))
            {
                //Adds the parameters name, and time
                command.Parameters.AddWithValue("@name", newApplicationName);
                command.Parameters.AddWithValue("@creation_datetime", DateTime.Now);

                try
                {
                    // Abre a conexão
                    connection.Open();
                    //Checks if rows were affected
                    int rowsAffected = command.ExecuteNonQuery(); // Executa o comando SQL
                    //If not then the application didnt post
                    if (rowsAffected == 0)
                    {
                        throw new Exception("No rows were affected by the insert operation.");
                    }
                    //Searches the app in DB and returns it to newApp and adds the res_type
                    // Busca a aplicação inserida
                    Application newApp = GetApplicationFromDatabase(newApplicationName);
                    newApp.Res_type = "application";
                    return newApp;
                }
                catch (SqlException ex)
                {
                    throw new ApplicationException("Error inserting application into the database.", ex);
                }
            }
        }

        // Método para atualizar uma aplicação existente
        public static Application UpdateToDatabase(string currentName, Application newApplication)
        {

            string newApplicationName = newApplication.Name.Replace(" ", "_");

            if (GetApplicationFromDatabase(currentName) == null)
            {
                throw new Exception("Application with the current name does not exist.");
            }
            //Create SQL connection to DB and creates a SQL querry string
            using (SqlConnection connection = new SqlConnection(connStr))
            using (SqlCommand command = new SqlCommand("UPDATE Application SET Name = @newName WHERE Name = @currentName", connection))
            {
              
                //Adds the parameters in the querry
                command.Parameters.AddWithValue("@newName", newApplicationName);
                command.Parameters.AddWithValue("@currentName", currentName);

                try
                {
                    // Abre a conexão
                    connection.Open();
                    // Executa o comando SQL
                    command.ExecuteNonQuery();
                    //Gets the app from the DB and changes the res_type
                    // Busca a aplicação atualizada
                    Application updatedApp = GetApplicationFromDatabase(newApplicationName);
                    updatedApp.Res_type = "application";
                    return updatedApp;
                }
                catch (SqlException ex)
                {
                   
                    throw new ApplicationException("Error updating application in the database.", ex);
                }
            }
        }

        // Método para deletar uma aplicação
        public static void DeleteFromDatabase(string name)
        {
            //Checks if the application exists
            Application app = GetApplicationFromDatabase(name);
            if (app == null)
            {
                throw new Exception("Application does not exist.");
            }
            //Checks if it has containers and deletes them if so
            // Deleta todos os containers associados à aplicação
            List<Containers> containers = (List<Containers>)ContainerHandler.GetAllContainersByParentIDInDatabase(app.Id);
            if (containers != null)
            {
                foreach (Containers container in containers)
                {
                    ContainerHandler.DeleteFromDatabase(name, container.Name);
                }
            }
            //Opens connections and creates the sql command
            using (SqlConnection connection = new SqlConnection(connStr))
            using (SqlCommand command = new SqlCommand("DELETE FROM Application WHERE Name = @Name", connection))
            {
                //adds sql parameters
                command.Parameters.AddWithValue("@Name", app.Name);

                try
                {
                    //Opens connection and executes the querry
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    throw new ApplicationException("Error deleting application from the database.", ex);
                }
            }
        }

    }
}
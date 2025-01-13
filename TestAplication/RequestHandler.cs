using System;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using RestSharp;

namespace TestAplication
{
    internal class RequestsHandler
    {


        // Método para obter um recurso do servidor como XDocument
        static public XDocument GetObject(string requestUri, RestClient client,string res_type)
        {
            try
            {
                // Creates and Executes a GET request
                // Cria uma requisição GET com cabeçalho personalizado
                RestRequest request = new RestRequest(requestUri, Method.Get);
                request.AddHeader("somiod-locate", res_type);
                RestResponse response = client.Execute(request);

                // Creates the XDocument
                XDocument xDoc = XDocument.Parse(response.Content);

                // Shows Status Code
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    MessageBox.Show("Resource does not exist");
                    return null;
                }

                MessageBox.Show(response.StatusCode.ToString());
                // Retorna o conteúdo como XDocument
                return xDoc;
            }
            catch (Exception)
            {
                // Exibe mensagem de erro caso o recurso não exista
                MessageBox.Show( res_type +  " does not exist");
                return null;
            }
        }

        // Método para excluir uma aplicação
        static public void DeleteApplication(string requestUri, RestClient client)
        {
            try
            {
                // Creates and Executes a Delete request
                RestRequest request = new RestRequest(requestUri, Method.Delete);
                RestResponse response = client.Execute(request);

                // Shows Status Code
                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    MessageBox.Show("Resource does not exist");
                }
                MessageBox.Show("Deleted");

            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
         
        }

        // Método para criar uma aplicação
        static public void PostApplication(string requestUri, RestClient client, string applicationName)
        {
            try
            {
                // Creates the Object Application
                Middleware.Models.Application application = new Middleware.Models.Application
                {
                    Name = applicationName,
                    Res_type = "application"
                };

                var request = new RestRequest(requestUri, Method.Post);

                // Adds the message body to the response
                request.AddObject(application);

                RestResponse response = client.Execute(request);
                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    MessageBox.Show("Application already exists");
                }
                else
                {
                    MessageBox.Show("Application created");
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        // Método para atualizar uma aplicação existente
        static public void PutAplication(string requestUri, RestClient client, string newApplicationName)
        {
            try
            {
                // Creates and Executes a PUT request
                RestRequest request = new RestRequest(requestUri, Method.Put);

                // Creates Application Object
                Middleware.Models.Application application = new Middleware.Models.Application
                {
                    Name = newApplicationName,
                    Res_type = "application"
                };

                // Adds the message body to the response
                request.AddXmlBody(application);

                RestResponse response = client.Execute(request);
                // Shows Status Code
                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    MessageBox.Show("Application does not exist");
                }
                MessageBox.Show("Application updated");


            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            
        }



        // Método para criar um container
        static public void PostContainer(string requestURI, RestClient client, string ContainerName)
        {
            try
            {

                // Creates the Object Application
                Middleware.Models.Containers Container = new Middleware.Models.Containers
                {
                    Name = ContainerName,
                    Res_type = "container"
                };
                var request = new RestRequest(requestURI, Method.Post);

                // Adds the message body to the response
                request.AddXmlBody(Container);

                RestResponse response = client.Execute(request);
                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    MessageBox.Show("Container already exists");
                }
                else
                {
                    MessageBox.Show("Container created");
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        // Método para atualizar um container existente
        static public void PutContainer(string requestURI, RestClient client, string newContainerName)
        {
            try
            {
                // Creates and Executes a PUT request
                RestRequest request = new RestRequest(requestURI, Method.Put);

                Middleware.Models.Containers Container = new Middleware.Models.Containers
                {
                    Name = newContainerName,
                    Res_type = "container"
                };

                // Adds the message body to the response
                request.AddXmlBody(Container);

                RestResponse response = client.Execute(request);
                // Shows Status Code
                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    MessageBox.Show("Container does not exist");
                }
                else
                {
                    MessageBox.Show("Container updated");
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        // Método para excluir um container
        static public void DeleteContainer(string requestUri, RestClient client)
        {
            try
            {
                // Creates and Executes a Delete request
                RestRequest request = new RestRequest(requestUri, Method.Delete);
                RestResponse response = client.Execute(request);

                // Shows Status Code
                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    MessageBox.Show("Resource does not exist");
                }
                else
                {
                    MessageBox.Show("Deleted");
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }


        // Método para criar um registro
        static public void PostRecord(string requestURI, RestClient client, string recordContent)
        {
            try
            {
                // Criar o objeto Record com a data correta
                Middleware.Models.Record record = new Middleware.Models.Record
                {
                    Name = "record_" + DateTime.Now.Ticks, // Gera um nome único
                    Content = recordContent,
                    Res_type = "record",
                    Creation_dt = DateTime.Now // Mantém como DateTime
                };

                // Formatar o campo Creation_datetime ao construir o XML
                string xmlBody = $@"
        <record>
            <name>{record.Name}</name>
            <content>{record.Content}</content>
            <res_type>{record.Res_type}</res_type>
            <creation_datetime>{record.Creation_dt.ToString("yyyy-MM-ddTHH:mm:ss")}</creation_datetime>
        </record>";

                // Criar a solicitação POST
                var request = new RestRequest(requestURI, Method.Post);
                request.AddHeader("Content-Type", "application/xml");
                request.AddParameter("application/xml", xmlBody, ParameterType.RequestBody);

                // Enviar o pedido
                RestResponse response = client.Execute(request);

                // Verificar a resposta
                if (response.StatusCode == System.Net.HttpStatusCode.Created)
                {
                    MessageBox.Show("Record created successfully!");
                }
                else
                {
                    MessageBox.Show($"Error: {response.StatusCode} - {response.Content}");
                }
            }
            catch (Exception e)
            {
                MessageBox.Show($"Error in PostRecord: {e.Message}");
            }
        }


        // Método para criar uma notificação
        static public void PostNotification(string requestURI, RestClient client, string notificationName, string eventName, string endpoint)
        {
            try
            {
                // Creates the Object Application
                Middleware.Models.Notification notification = new Middleware.Models.Notification
                {
                    Name = notificationName,
                    Res_type = "notification",
                    Event = eventName,
                    Endpoint = endpoint
                };


                var request = new RestRequest(requestURI, Method.Post);

                // Adds the message body to the response
                request.AddXmlBody(notification);


                RestResponse response = client.Execute(request);
                if (response.StatusCode == System.Net.HttpStatusCode.Created)
                {
                    MessageBox.Show("Notification Created");
                }
                else
                {
                    MessageBox.Show(response.Content.ToString());
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        // Método para excluir um registro
        static public void DeleteRecord(string requestUri, RestClient client)
        {
            try
            {
                // Criar e executar a solicitação DELETE
                RestRequest request = new RestRequest(requestUri, Method.Delete);
                request.AddHeader("Content-Type", "application/xml");

                // Enviar a solicitação
                RestResponse response = client.Execute(request);

                // Verificar o status da resposta
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    MessageBox.Show("Record deleted successfully!");
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    MessageBox.Show("Record with the given ID not found. Please check and try again.");
                }
                else
                {
                    MessageBox.Show($"Failed to delete record: {response.StatusCode} - {response.Content}");
                }
            }
            catch (Exception e)
            {
                MessageBox.Show($"Error in DeleteRecord: {e.Message}");
            }
        }

        // Método para excluir uma notificação
        static public void DeleteNotification(string requestUri, RestClient client)
        {
            try
            {
                // Creates and Executes a Delete request
                RestRequest request = new RestRequest(requestUri, Method.Delete);
                RestResponse response = client.Execute(request);

                // Shows Status Code
                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    MessageBox.Show("Resource does not exist");
                }
                else
                {
                    MessageBox.Show("Deleted");
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }


    }
}

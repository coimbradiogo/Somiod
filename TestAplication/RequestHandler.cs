using System;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using RestSharp;

namespace TestAplication
{
    internal class RequestsHandler
    {

        

        static public XDocument GetObject(string requestUri, RestClient client,string res_type)
        {
            try
            {
                // Creates and Executes a GET request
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
                return xDoc;
            }
            catch (Exception)
            {
                MessageBox.Show( res_type +  " does not exist");
                return null;
            }
        }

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


        static public void PostRecord(string requestURI, RestClient client, string recordContent)
        {
            try
            {
                // Creates the Object Application
                Middleware.Models.Record record = new Middleware.Models.Record
                {
                    Content = recordContent,
                    Res_type = "record"
                };

                var request = new RestRequest(requestURI, Method.Post);

                // Adds the message body to the response
                request.AddXmlBody(record);
                RestResponse response = client.Execute(request);
                MessageBox.Show(response.Content);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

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

        static public void DeleteRecord(string requestUri, RestClient client)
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

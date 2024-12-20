using RestSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Xml.Serialization;
using uPLibrary.Networking.M2Mqtt;
using uPLibrary.Networking.M2Mqtt.Messages;

namespace television
{
    public partial class Television : Form
    {
        MqttClient mClient = null;
        string endpoint = "127.0.0.1";
        string baseURI = @"https://localhost:44366";
        RestClient client = null;
        string aContainer = "";
        string eventMqt = "";
        Timer httpTimer = null;
        public Television()
        {
            InitializeComponent(); 
        }

        private void Television_Load(object sender, EventArgs e)
        {
            this.Text = "Television";
            client = new RestClient(baseURI);
            textBoxApplicationName.Text = "television";
            textBoxContainerName.Text = "television_container";
            textBoxNotificationName.Text = "sub";
            textBoxNotificationEndPoint.Text = "127.0.0.1";
            comboBoxEventType.Text = "creation";

        }

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            if (typeOfOperation.SelectedItem == null)
            {
                MessageBox.Show("Please select a type of operation.");
                return;
            }

            string applicationName = textBoxApplicationName.Text;
            string containerName = textBoxContainerName.Text;
            string notificationName = textBoxNotificationName.Text;

            if (applicationName.Equals("") && containerName.Equals("") && notificationName.Equals(""))
            {
                MessageBox.Show("Please fill out application, container, and notification name");
                return;
            }

            string notificationEventType = comboBoxEventType.GetItemText(comboBoxEventType.SelectedItem);
            if (!notificationEventType.Equals("creation") && !notificationEventType.Equals("deletion") && !notificationEventType.Equals("creation and deletion"))
            {
                MessageBox.Show("Notification event not properly selected");
                return;
            }

            string notificationEndPoint = textBoxNotificationEndPoint.Text;
            if (notificationEndPoint.Equals(""))
            {
                MessageBox.Show("Notification endpoint cannot be empty");
                return;
            }

            applicationName = applicationName.Replace(" ", "-");
            containerName = containerName.Replace(" ", "-");

            try
            {
                // Disconnect the timer if it's already running
                if (httpTimer != null && httpTimer.Enabled)
                {
                    httpTimer.Stop();
                    httpTimer.Dispose();
                }

                // Disconnect MQTT if it's already connected
                if (mClient != null && mClient.IsConnected)
                {
                    mClient.Disconnect();
                }

                string requestName = $"/api/somiod/{applicationName}";
                string requestContainer = "/api/somiod/" + applicationName + "/container/" + containerName;

                XDocument applicationExists = GetObject(requestName, client, "application");
                XDocument containerExists = GetObject(requestContainer, client, "container");

                if (applicationExists == null)
                {
                    Middleware.Models.Application appCreated = createApplication(applicationName);
                    if (appCreated != null)
                    {
                        applicationName = appCreated.Name;
                    }
                }

                if (containerExists == null)
                {
                    Middleware.Models.Containers containerCreated = createContainer(containerName, applicationName);
                    if (containerCreated != null)
                    {
                        containerName = containerCreated.Name;
                    }
                }

                if (typeOfOperation.SelectedItem.Equals("HTTP"))
                {
                    // If HTTP is selected, start a timer to periodically check the last data
                    httpTimer = new Timer();
                    httpTimer.Interval = 5000; // 5 seconds interval
                    httpTimer.Tick += (timerSender, timerEvent) =>
                    {
                        HttpOperation(applicationName, containerName);
                    };
                    httpTimer.Start();

                }
                else
                {
                    if (httpTimer != null && httpTimer.Enabled)
                    {
                        httpTimer.Stop();
                        httpTimer.Dispose();
                    }
                    // If MQTT is selected, connect to Mosquitto
                    string responseNotification = createNotification(notificationEventType, notificationEndPoint, notificationName, containerName, applicationName);
                    if (!responseNotification.Contains("exists"))
                    {
                        string topic = applicationName + "/" + containerName;
                        connectToMosquitto(topic);
                        aContainer = containerName;
                        eventMqt = notificationEventType;
                        if (applicationExists != null || containerExists != null)
                        {
                            MessageBox.Show("Application or Container already exists and connected");
                        }
                        else
                        {
                            MessageBox.Show("Created and Connected to Server Successfully");
                        }
                    }
                    else
                    {
                        MessageBox.Show(responseNotification);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not connect to the server: {ex.Message}");
            }

        }

        private void HttpOperation(string applicationName, string containerName)
        {

            // If HTTP is selected, start a timer to periodically check the last data
            Timer timer = new Timer();
            timer.Interval = 5000; // 5 seconds interval
            timer.Tick += (timerSender, timerEvent) =>
            {
                string lastData = getLastRecord(applicationName, containerName);
                if (lastData != null)
                {
                    // Check the content and display appropriate message box
                    if (lastData.Equals("ON"))
                    {

                        pictureBox1.Image = Properties.Resources.television_on1;
                    }
                    else if (lastData.Equals("OFF"))
                    {
                        pictureBox1.Image = Properties.Resources.television_off1;
                    }
                }
                else
                {
                    MessageBox.Show("No data found");
                }
            };
            timer.Start();

        }
        private string getLastRecord(string applicationName, string containerName)
        {
            try
            {
                // Criação e execução do GET request
                RestRequest request = new RestRequest("api/somiod/" + applicationName + "/" + containerName, Method.Get);
                request.AddHeader("somiod-locate", "record");
                RestResponse response = client.Execute(request);

                // Verificar se a resposta é válida
                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    MessageBox.Show("Resource does not exist");
                    return null;
                }
                if (string.IsNullOrWhiteSpace(response.Content))
                {
                    MessageBox.Show("No data found in the response.");
                    return null;
                }

                try
                {
                    // Processar o conteúdo como XML
                    XDocument xDoc = XDocument.Parse(response.Content);
                    XElement lastData = xDoc.Descendants("record").LastOrDefault();

                    if (lastData != null)
                    {
                        return lastData.Element("content")?.Value;
                    }
                    else
                    {
                        MessageBox.Show("No record data found.");
                        return null;
                    }
                }
                catch (System.Xml.XmlException ex)
                {
                    MessageBox.Show($"Error parsing XML: {ex.Message}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error connecting to server: {ex.Message}");
                return null;
            }
        }



        private void connectToMosquitto(string topic)
        {
            try
            {
                Console.WriteLine($"Attempting to connect to Mosquitto broker at {endpoint}...");
                mClient = new MqttClient(endpoint);
                mClient.Connect(Guid.NewGuid().ToString());

                if (!mClient.IsConnected)
                {
                    Console.WriteLine("Failed to connect to Mosquitto broker.");
                    MessageBox.Show("Failed to connect to Mosquitto broker.");
                    return;
                }

                Console.WriteLine("Connected to Mosquitto broker successfully.");
                mClient.MqttMsgPublishReceived += client_MqttMsgPublishReceived;
              

                Console.WriteLine($"Subscribing to topic: {topic}");
                mClient.Subscribe(new string[] { topic }, new byte[] { MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE });
                Console.WriteLine($"Subscribed to topic: {topic}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to Mosquitto: {ex.Message}");
                MessageBox.Show($"Error connecting to Mosquitto: {ex.Message}");
            }
        }


        void client_MqttMsgPublishReceived(object sender, MqttMsgPublishEventArgs e)
        {
            string body = Encoding.UTF8.GetString(e.Message);
            Console.WriteLine($"Raw message: {body}");

            string[] vars = body.Split(';');
            if (vars.Length != 2)
            {
                MessageBox.Show("Malformed message received");
                return;
            }

            string eventMosquitto = vars[0].ToLower();
            string message = vars[1];

            Console.WriteLine($"Event: {eventMosquitto}, Message: {message}");

            if (!eventMqt.Contains(eventMosquitto))
            {
                Console.WriteLine("Ignoring message: Event does not match.");
                return;
            }

            if (message.Equals("ON"))
            {
                Console.WriteLine("Turning television ON.");
                pictureBox1.Image = Properties.Resources.television_on1;
            }
            else if (message.Equals("OFF"))
            {
                Console.WriteLine("Turning television OFF.");
                pictureBox1.Image = Properties.Resources.television_off1;
            }
            else
            {
                Console.WriteLine("Unknown command received.");
            }
        }


        private Middleware.Models.Application createApplication(string applicationName)
        {
            try
            {
                // Creates the Object Application
                Middleware.Models.Application application = new Middleware.Models.Application
                {
                    Name = applicationName,
                    Res_type = "application"
                };

                // Sends Application to the server
                var request = new RestRequest("/api/somiod", Method.Post);
                request.AddXmlBody(application);
                RestResponse<Middleware.Models.Application> response = client.Execute<Middleware.Models.Application>(request);

                // RestSharp automatically handles XML deserialization
                if (response.ErrorException != null)
                {
                    throw response.ErrorException;
                }
                return response.Data;
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("exists"))
                {
                    return null;
                }
                throw new Exception("Could not create application");
            }
        }

        private Middleware.Models.Containers createContainer(string containerName, string applicationName)
        {
            try
            {
                // Creates the Object container
                Middleware.Models.Containers container = new Middleware.Models.Containers
                {
                    Name = containerName,
                    Res_type = "container"
                };

                // Sends container to the server
                var request = new RestRequest("/api/somiod/" + applicationName, Method.Post);
                request.AddXmlBody(container);
                RestResponse<Middleware.Models.Containers> response = client.Execute<Middleware.Models.Containers>(request);

                if (response.ErrorException != null)
                {
                    throw response.ErrorException;
                }

                return response.Data;

            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("exists"))
                {
                    return null;
                }
                throw new Exception("Could not create container");
            }
        }

        private string createNotification(string notificationEventType, string notificationEndPoint, string notificationName, string containerName, string applicationName)
        {
            try
            {
                Middleware.Models.Notification notification = new Middleware.Models.Notification
                {
                    Name = notificationName,
                    Res_type = "notification",
                    Event = notificationEventType,
                    Endpoint = notificationEndPoint
                };

                var request = new RestRequest($"/api/somiod/{applicationName}/{containerName}", Method.Post);
                request.AddHeader("Content-Type", "application/xml");
                request.AddXmlBody(notification);

                RestResponse response = client.Execute(request);

                if (response.StatusCode == HttpStatusCode.Created || response.StatusCode == HttpStatusCode.OK)
                {
                    return "Notification created successfully.";
                }
                else
                {
                    return $"Error creating notification: {response.StatusCode} - {response.Content}";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                return "Could not create notification.";
            }
        }

        static public XDocument GetObject(string requestUri, RestClient client, string res_type)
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
                if (response.StatusCode == HttpStatusCode.NotFound)
                {

                    return null;
                }

                return xDoc;
            }
            catch (Exception)
            {

                return null;
            }
        }
    }
    }

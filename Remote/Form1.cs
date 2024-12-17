using RestSharp;
using System;
using System.Net;
using System.Windows.Forms;
using System.Xml;

namespace Remote
{
    public partial class Remote : Form
    {
        string baseURI = @"https://localhost:44366";
        RestClient client = null;

        public Remote()
        {
            InitializeComponent();
            client = new RestClient(baseURI);
        }

        private void GetApplications()
        {
            appComboBox.Items.Clear();
    
            // Creates and Executes a GET request
            RestRequest request = new RestRequest("/api/somiod/", Method.Get);
            request.AddHeader("somiod-locate", "application");
            RestResponse response = client.Execute(request);

            if (response.StatusCode != HttpStatusCode.OK)
            {
                MessageBox.Show("Could not retrieve applications due to bad request");
                return;
            }

            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(response.Content);

                XmlNamespaceManager ns = new XmlNamespaceManager(xmlDoc.NameTable);
                ns.AddNamespace("ns", "urn:ipl:somiod:schemas");

                XmlNodeList list = xmlDoc.SelectNodes("/ArrayOfApplication/Application/name");

                if (list == null)
                {
                    throw new Exception("Could not retrieve the applications");
                }
                foreach (XmlNode item in list)
                {
                    appComboBox.Items.Add(item.InnerText);
                }
            }
            catch (Exception ex)
            {
                // Handle the XML parsing exception or any other exception if needed
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
        private void GetContainersFromApplication()
        {
            containerComboBox.Items.Clear();

            if (appComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select an application first.");
                return;
            }

            string applicationSelected = appComboBox.SelectedItem.ToString();

            // Criação da requisição
            RestRequest request = new RestRequest($"/api/somiod/{applicationSelected}/containers", Method.Get);
            request.AddHeader("somiod-locate", "container");

            // Execução da requisição
            RestResponse response = client.Execute(request);

            if (response.StatusCode != HttpStatusCode.OK)
            {
                MessageBox.Show($"Could not retrieve containers: {response.StatusCode}\n{response.Content}");
                return;
            }

            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(response.Content);

                // Ajuste na seleção dos nós
                XmlNodeList list = xmlDoc.SelectNodes("//Containers/name");

                if (list == null || list.Count == 0)
                {
                    MessageBox.Show("No containers found in this application.");
                    return;
                }

                // Adicionar os nomes dos containers ao ComboBox
                foreach (XmlNode item in list)
                {
                    containerComboBox.Items.Add(item.InnerText);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error parsing response: {ex.Message}");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }


        private void appComboBox_MouseClick(object sender, MouseEventArgs e)
        {
            GetApplications();
        }

        private void appComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetContainersFromApplication();
        }

        private void onButton_Click(object sender, EventArgs e)
        {
            try
            {
            

                if (appComboBox.SelectedItem == null || containerComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Please select an application and container first");
                    return;
                }
                // Creates the Object Application
                Middleware.Models.Record record = new Middleware.Models.Record
                {
                    Content = "ON",
                    Res_type = "record"
                };
                
                string application = appComboBox.SelectedItem.ToString();
                string container = containerComboBox.SelectedItem.ToString();
                var request = new RestRequest("/api/somiod/" + application + "/" + container, Method.Post);

                // Adds the message body to the response
                request.AddXmlBody(record);

                RestResponse response = client.Execute(request);
            }
            catch (Exception)
            {
                throw new Exception("Error Connection to Server");
            }
        }

        private void offButton_Click(object sender, EventArgs e)
        {
            try
            {
           

                if (appComboBox.SelectedItem == null || containerComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Please select an application and container first");
                    return;
                }
                // Creates the Object Application
                Middleware.Models.Record record = new Middleware.Models.Record
                {
                    Content = "OFF",
                    Res_type = "record"
                };

                string application = appComboBox.SelectedItem.ToString();
                string container = containerComboBox.SelectedItem.ToString();
                var request = new RestRequest("/api/somiod/" + application + "/" + container, Method.Post);

                // Adds the message body to the response
                request.AddXmlBody(record);

                RestResponse response = client.Execute(request);
            }
            catch (Exception)
            {
                throw new Exception("Error Connection to Server");
            }
        }
    }
}

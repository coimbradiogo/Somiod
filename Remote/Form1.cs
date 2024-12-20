using RestSharp;
using System;
using System.Net;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using uPLibrary.Networking.M2Mqtt;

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

            // Criar requisição GET para buscar as aplicações
            RestRequest request = new RestRequest("/api/somiod/", Method.Get);
            request.AddHeader("somiod-locate", "application");
            RestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(response.Content);
                XmlNodeList list = xmlDoc.SelectNodes("/ArrayOfApplication/Application/name");

                foreach (XmlNode item in list)
                {
                    appComboBox.Items.Add(item.InnerText);
                }
            }
            else
            {
                MessageBox.Show($"Error fetching applications: {response.StatusCode}");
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

                Middleware.Models.Record record = new Middleware.Models.Record
                {
                    Content = "ON",
                    Res_type = "record"
                };

                string application = appComboBox.SelectedItem.ToString();
                string container = containerComboBox.SelectedItem.ToString();

                var request = new RestRequest($"/api/somiod/{application}/{container}", Method.Post);
                request.AddHeader("Content-Type", "application/xml");
                request.AddHeader("somiod-locate", "record");
                request.AddXmlBody(record);

                RestResponse response = client.Execute(request);

                if (response.StatusCode == HttpStatusCode.Created)
                {
                    MessageBox.Show("Message 'ON' sent successfully.");
                }
                else
                {
                    MessageBox.Show($"Error: {response.StatusCode} - {response.Content}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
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

                // Criação do registro
                Middleware.Models.Record record = new Middleware.Models.Record
                {
                    Content = "OFF",
                    Res_type = "record"
                };

                string application = appComboBox.SelectedItem.ToString();
                string container = containerComboBox.SelectedItem.ToString();

                // Criação do request
                var request = new RestRequest($"/api/somiod/{application}/{container}", Method.Post);
                request.AddHeader("Content-Type", "application/xml");
                request.AddXmlBody(record);

                RestResponse response = client.Execute(request);

                if (response.StatusCode == HttpStatusCode.Created)
                {
                    MessageBox.Show($"Message 'OFF' sent to topic '{application}/{container}' on Mosquitto.");
                }
                else
                {
                    Console.WriteLine($"Error Status: {response.StatusCode}");
                    Console.WriteLine($"Response Content: {response.Content}");

                    MessageBox.Show($"Error: {response.StatusCode} - {response.Content}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error Connection to Server: {ex.Message}");
            }
        }


    }
}

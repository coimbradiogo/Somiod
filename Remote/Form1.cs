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
        // Define a URI base para comunicação com o servidor principal
        string baseURI = @"https://localhost:44366";
        RestClient client = null;

        public Remote()
        {
            InitializeComponent();
            // Inicializa o cliente RestSharp
            client = new RestClient(baseURI);
        }

        // Método para buscar todas as aplicações disponíveis
        private void GetApplications()
        {
            // Limpa os itens existentes no ComboBox
            appComboBox.Items.Clear();

            // Cria uma requisição GET para o endpoint de aplicações
            RestRequest request = new RestRequest("/api/somiod/", Method.Get);
            // Adiciona um cabeçalho personalizado
            request.AddHeader("somiod-locate", "application");
            // Executa a requisição
            RestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                // Carrega a resposta como XML
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(response.Content);
                XmlNodeList list = xmlDoc.SelectNodes("/ArrayOfApplication/Application/name");

                // Adiciona cada aplicação ao ComboBox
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

        // Método para buscar todos os containers associados a uma aplicação
        private void GetContainersFromApplication()
        {
            // Limpa os itens existentes no ComboBox
            containerComboBox.Items.Clear();

            if (appComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select an application first.");
                return;
            }

            // Obtém a aplicação selecionada
            string applicationSelected = appComboBox.SelectedItem.ToString();

            // Cria a requisição GET para containers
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
                // Carrega a resposta como XML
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
                // Adiciona os containers ao ComboBox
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


        // Evento acionado ao clicar no ComboBox de aplicações
        private void appComboBox_MouseClick(object sender, MouseEventArgs e)
        {
            // Atualiza a lista de aplicações
            GetApplications();
        }

        // Evento acionado ao selecionar uma aplicação
        private void appComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Atualiza a lista de containers
            GetContainersFromApplication();
        }

        // Evento acionado ao clicar no botão "ON"
        private void onButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (appComboBox.SelectedItem == null || containerComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Please select an application and container first");
                    return;
                }

                // Cria um registro com conteúdo "ON"
                Middleware.Models.Record record = new Middleware.Models.Record
                {
                    Content = "ON",
                    Res_type = "record"
                };

                string application = appComboBox.SelectedItem.ToString();
                string container = containerComboBox.SelectedItem.ToString();

                // Cria uma requisição POST para enviar o registro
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




        // Evento acionado ao clicar no botão "OFF"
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
                // Cria um registro com conteúdo "OFF"
                Middleware.Models.Record record = new Middleware.Models.Record
                {
                    Content = "OFF",
                    Res_type = "record"
                };

                string application = appComboBox.SelectedItem.ToString();
                string container = containerComboBox.SelectedItem.ToString();

                // Criação do request
                // Cria uma requisição POST para enviar o registro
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

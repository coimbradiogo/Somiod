using RestSharp;
using System;
using System.Windows.Forms;
using System.Xml.Linq;


namespace TestAplication
{
    public partial class Form1 : Form
    {
        // Base URI para o servidor
        string baseURI = @"https://localhost:44366";
        // Cliente para enviar as requisições REST
        RestClient client = null;
        public Form1()
        {
            InitializeComponent();
            // Inicializa o cliente com o URI base
            client = new RestClient(baseURI);
        }
        private void buttonGetAllApplications_Click(object sender, EventArgs e)
        {
            // Limpa o texto da caixa de texto
            TextBoxListAllApplications.Clear();
            // Endpoint para obter todas as aplicações
            string requestUri = "/api/somiod/";

            // Faz a requisição e obtém o XML das aplicações
            XDocument xDoc = RequestsHandler.GetObject(requestUri, client,"application");

            if (xDoc == null)
            {
                // Mensagem de erro se não houver aplicações
                MessageBox.Show("No Applications were found");
            }
            else
            {
                // Exibe o XML no TextBox
                TextBoxListAllApplications.Text = xDoc.ToString();
            }
          

        }

        private void buttonGetApplication_Click(object sender, EventArgs e)
        {
            // Limpa a caixa de texto rica
            richTextBox1.Clear();
            // Obtém o nome da aplicação
            string applicationName = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(applicationName))
            {
                // Verifica se o nome da aplicação foi inserido
                MessageBox.Show("Please enter the application name");
                return;
            }

            // Endpoint para obter uma aplicação específica
            string requestUri = $"/api/somiod/{applicationName}";
            XDocument xDoc = RequestsHandler.GetObject(requestUri, client,"application");


            if (xDoc == null)
            {
                // Mensagem de erro se a aplicação não for encontrada
                MessageBox.Show("No Application was found");
            }
            else
            {
                // Exibe o XML da aplicação no RichTextBox
                richTextBox1.Text = xDoc.ToString();
            }
           
        }

        private void buttonPOSTApplication_Click(object sender, EventArgs e)
        {
            // Obtém o nome da aplicação
            string applicationName = textBoxApplicationName.Text.Trim();

            if (string.IsNullOrEmpty(applicationName))
            {
                // Mensagem de aviso
                MessageBox.Show("No application name given, generating a unique one");
                
            }

            // Endpoint para criar uma nova aplicação
            string requestUri = "/api/somiod/";

            try
            {
                // Faz o POST para criar a aplicação
                RequestsHandler.PostApplication(requestUri, client, applicationName);
            }
            catch (Exception ex)
            {
                // Exibe erros na requisição
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void buttonPUTApplication_Click(object sender, EventArgs e)
        {
            // Nome da aplicação atual
            string applicationName = textBoxApplicationName.Text.Trim();
            // Novo nome da aplicação
            string newApplicationName = textBoxApplicationNewName.Text.Trim();

            if (string.IsNullOrEmpty(applicationName) || string.IsNullOrEmpty(newApplicationName))
            {
                // Valida os campos
                MessageBox.Show("Please enter both application names");
                return;
            }

            // Endpoint para atualizar a aplicação
            string requestUri = $"/api/somiod/{applicationName}";

            try
            {
                // Faz o PUT para atualizar a aplicação
                RequestsHandler.PutAplication(requestUri, client, newApplicationName);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void buttonDELETEApplication_Click(object sender, EventArgs e)
        {
            // Verifies if Application Name Input is Empty
            // Nome da aplicação a ser excluída
            string applicationName = textBoxApplicationName.Text.Trim();

            if (string.IsNullOrEmpty(applicationName))
            {
                // Valida se o nome foi inserido
                MessageBox.Show("Please enter the application name");
                return;
            }

            // Makes the Delete Request
            // Endpoint para excluir a aplicação
            string requestUri = "/api/somiod/" + applicationName;

            try
            {
                // Faz o DELETE para excluir a aplicação
                RequestsHandler.DeleteApplication(requestUri, client);
            }
            catch (Exception ex)
            {
                // Exibe erros
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void buttonGetAllContainers_Click(object sender, EventArgs e)
        {
            // Limpa a caixa de texto rica
            richTextBoxListContainers.Clear();
            // Obtém o nome da aplicação
            string applicationName = textBoxApplicationNameContainer.Text;
            if (string.IsNullOrEmpty(applicationName))
            {
                // Valida o campo
                MessageBox.Show("Please enter application name");
                return;
            }

            // Endpoint para obter os containers
            string requestURI = "/api/somiod/" + applicationName + "/containers";
            XDocument xDoc = RequestsHandler.GetObject(requestURI, client, "container");

            if (xDoc == null)
            {
                // Verifica se containers foram encontrados
                MessageBox.Show("No containers were found");
            }
            // Exibe os containers no RichTextBox
            else { richTextBoxListContainers.Text = xDoc.ToString();}
          
        }

        private void buttonGetContainer_Click(object sender, EventArgs e)
        {
            richTextBoxSpecificContainer.Clear();
            // Nome da aplicação
            string applicationName = textBoxApplicationNameContainer.Text;
            // Nome do container
            string containerName = textBoxGetContainerName.Text;
            if (string.IsNullOrEmpty(applicationName) || string.IsNullOrEmpty(containerName))
            {
                // Valida os campos
                MessageBox.Show("Please enter both application name and container name");
                return;
            }
            // Endpoint para obter um container
            string requestURI = "/api/somiod/" + applicationName + "/container/" + containerName;
            XDocument xDoc = RequestsHandler.GetObject(requestURI, client, "container");

            if (xDoc == null)
            {
                 MessageBox.Show("No container was found");

            }
            else {
                richTextBoxSpecificContainer.Text = xDoc.ToString();
            }
        }

        private void buttonPOSTContainer_Click(object sender, EventArgs e)
        {
            // Verifies if Application Name Input is Empty
            // Nome da aplicação
            string applicationName = textBoxApplicationNameContainer.Text;
            // Nome do container
            string containerName = textBoxContainerName.Text;

            if (string.IsNullOrEmpty(applicationName) || string.IsNullOrEmpty(containerName))
            {
                // Valida os campos
                MessageBox.Show("Please enter both application name and container name");
                return;
            }
            // Makes the Put Request
            // Endpoint para criar um container
            string requestURI = "/api/somiod/" + applicationName;
            try
            {
                // Faz o POST para criar o container
                RequestsHandler.PostContainer(requestURI, client, containerName);
            }
            catch (Exception ex)
            {
                // Trata exceções
                throw new Exception(ex.Message);
            }
        }

        // Restante do código segue um padrão semelhante.

        private void buttonPUTContainer_Click(object sender, EventArgs e)
        {
            string applicationName = textBoxApplicationNameContainer.Text;
            string newContainerName = textBoxContainerNewName.Text;
            string containerName = textBoxContainerName.Text;
            if (string.IsNullOrEmpty(applicationName) || string.IsNullOrEmpty(containerName) || string.IsNullOrEmpty(newContainerName))
            {
                MessageBox.Show("Please enter both application name and container name");
                return;
            }
            // Makes the Put Request
            string requestURI = "/api/somiod/" + applicationName + "/" + containerName;
            try
            {
                RequestsHandler.PutContainer(requestURI, client, newContainerName);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void buttonDELETEContainer_Click(object sender, EventArgs e)
        {
            string applicationName = textBoxApplicationNameContainer.Text;
            string containerName = textBoxContainerName.Text;

            if (string.IsNullOrEmpty(applicationName) || string.IsNullOrEmpty(containerName))
            {
                MessageBox.Show("Please enter both application name and container name");
                return;
            }
            string requestURI = "/api/somiod/" + applicationName + "/" + containerName;
            try
            {
                RequestsHandler.DeleteContainer(requestURI, client);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void buttonPOSTRecord_Click(object sender, EventArgs e)
        {
            // Verifies if Application Name Input is Empty
            string applicationName = textBoxApplicationNameRecord.Text;
            string containerName = textBoxContainerNameRecord.Text;
            string recordContent = richTextBoxRecordContent.Text;
   
            if (string.IsNullOrEmpty(applicationName) || string.IsNullOrEmpty(containerName) || string.IsNullOrEmpty(recordContent))
            {
                MessageBox.Show("Please enter both application name,container name and record content");
                return;
            }
            // Makes the Put Request
            string requestURI = "/api/somiod/" + applicationName + "/" + containerName;
            try
            {
                RequestsHandler.PostRecord(requestURI, client, recordContent);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void buttonDELETERecord_Click(object sender, EventArgs e)
        {
            string applicationName = textBoxApplicationNameRecord.Text.Trim();
            string containerName = textBoxContainerNameRecord.Text.Trim();
            string recordId = textBoxRecordID.Text.Trim(); // O ID é inserido aqui

            if (string.IsNullOrEmpty(applicationName) || string.IsNullOrEmpty(containerName) || string.IsNullOrEmpty(recordId))
            {
                MessageBox.Show("Please enter the application name, container name, and record ID.");
                return;
            }

            // Construir a URL DELETE para utilizar o ID
            string requestURI = $"/api/somiod/{applicationName}/{containerName}/record/{recordId}";

            try
            {
                RequestsHandler.DeleteRecord(requestURI, client);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }




        private void buttonPOSTNotification_Click(object sender, EventArgs e)
        {
            string applicationName = textBoxApplicationNameNotification.Text;
            string containerName = textBoxContainerNameNotification.Text;
            string notificationName = textBoxNotificationNamePOST.Text;
            string notificationEvent = comboBoxNotificationEvents.SelectedItem.ToString();
            MessageBox.Show(notificationEvent);
            string notificationEndpoint = textBoxEndPoint.Text;

            if (string.IsNullOrEmpty(applicationName) || string.IsNullOrEmpty(containerName) || string.IsNullOrEmpty(notificationName) || string.IsNullOrEmpty(notificationEvent) || string.IsNullOrEmpty(notificationEndpoint))
            {
                MessageBox.Show("Please fill all the information");
                return;
            }
            // Makes the Post Request
            string requestURI = "/api/somiod/" + applicationName + "/" + containerName;
            try
            {
                RequestsHandler.PostNotification(requestURI, client, notificationName, notificationEvent, notificationEndpoint);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void buttonDELETENotification_Click(object sender, EventArgs e)
        {
            string applicationName = textBoxApplicationNameNotification.Text;
            string containerName = textBoxContainerNameNotification.Text;
            string notificationName = textBoxNotificationNamePOST.Text;


            if (string.IsNullOrEmpty(applicationName) || string.IsNullOrEmpty(containerName) || string.IsNullOrEmpty(notificationName))
            {
                MessageBox.Show("Please fill all the information");
                return;
            }
            // Makes the Delete Request
            string requestURI = "/api/somiod/" + applicationName + "/" + containerName + "/" + notificationName;
            try
            {
                RequestsHandler.DeleteNotification(requestURI, client);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

 
    }
}

using RestSharp;
using System;
using System.Windows.Forms;
using System.Xml.Linq;


namespace TestAplication
{
    public partial class Form1 : Form
    {
        string baseURI = @"https://localhost:44366";
        RestClient client = null;
        public Form1()
        {
            InitializeComponent();
            client = new RestClient(baseURI);
        }
        private void buttonGetAllApplications_Click(object sender, EventArgs e)
        {
            TextBoxListAllApplications.Clear();
            string requestUri = "/api/somiod/";

            XDocument xDoc = RequestsHandler.GetObject(requestUri, client,"application");

            if (xDoc == null)
            {
                MessageBox.Show("No Applications were found");
            }
            else
            {
                TextBoxListAllApplications.Text = xDoc.ToString();
            }
          

        }

        private void buttonGetApplication_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            string applicationName = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(applicationName))
            {
                MessageBox.Show("Please enter the application name");
                return;
            }

            string requestUri = $"/api/somiod/{applicationName}";
            XDocument xDoc = RequestsHandler.GetObject(requestUri, client,"application");


            if (xDoc == null)
            {
                MessageBox.Show("No Application was found");
            }
            else
            {
                richTextBox1.Text = xDoc.ToString();
            }
           
        }

        private void buttonPOSTApplication_Click(object sender, EventArgs e)
        {
            string applicationName = textBoxApplicationName.Text.Trim();

            if (string.IsNullOrEmpty(applicationName))
            {
                MessageBox.Show("No application name given, generating a unique one");
                
            }

            string requestUri = "/api/somiod/";

            try
            {
                RequestsHandler.PostApplication(requestUri, client, applicationName);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void buttonPUTApplication_Click(object sender, EventArgs e)
        {
            string applicationName = textBoxApplicationName.Text.Trim();
            string newApplicationName = textBoxApplicationNewName.Text.Trim();

            if (string.IsNullOrEmpty(applicationName) || string.IsNullOrEmpty(newApplicationName))
            {
                MessageBox.Show("Please enter both application names");
                return;
            }

            string requestUri = $"/api/somiod/{applicationName}";

            try
            {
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
            string applicationName = textBoxApplicationName.Text.Trim();

            if (string.IsNullOrEmpty(applicationName))
            {
                MessageBox.Show("Please enter the application name");
                return;
            }

            // Makes the Delete Request
            string requestUri = "/api/somiod/" + applicationName;

            try
            {
                RequestsHandler.DeleteApplication(requestUri, client);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void buttonGetAllContainers_Click(object sender, EventArgs e)
        {
            richTextBoxListContainers.Clear();
            string applicationName = textBoxApplicationNameContainer.Text;
            if (string.IsNullOrEmpty(applicationName))
            {
                MessageBox.Show("Please enter application name");
                return;
            }

            string requestURI = "/api/somiod/" + applicationName + "/containers";
            XDocument xDoc = RequestsHandler.GetObject(requestURI, client, "container");

            if (xDoc == null)
            {
                MessageBox.Show("No containers were found");
            }
            else { richTextBoxListContainers.Text = xDoc.ToString();}
          
        }

        private void buttonGetContainer_Click(object sender, EventArgs e)
        {
            richTextBoxSpecificContainer.Clear();
            string applicationName = textBoxApplicationNameContainer.Text;
            string containerName = textBoxGetContainerName.Text;
            if (string.IsNullOrEmpty(applicationName) || string.IsNullOrEmpty(containerName))
            {
                MessageBox.Show("Please enter both application name and container name");
                return;
            }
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
            string applicationName = textBoxApplicationNameContainer.Text;
            string containerName = textBoxContainerName.Text;

            if (string.IsNullOrEmpty(applicationName) || string.IsNullOrEmpty(containerName))
            {
                MessageBox.Show("Please enter both application name and container name");
                return;
            }
            // Makes the Put Request
            string requestURI = "/api/somiod/" + applicationName;
            try
            {
                RequestsHandler.PostContainer(requestURI, client, containerName);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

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

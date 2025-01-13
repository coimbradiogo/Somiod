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
        // Cliente MQTT e configurações do servidor
        MqttClient mClient = null;
        // Endereço do broker Mosquitto
        string endpoint = "127.0.0.1";
        // Endereço base do servidor principal
        string baseURI = @"https://localhost:44366";
        // Cliente RestSharp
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
            // Configurações iniciais da interface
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
            // Verifica se um tipo de operação foi selecionado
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
                // Desativa o timer caso ele esteja em execução
                if (httpTimer != null && httpTimer.Enabled)
                {
                    httpTimer.Stop();
                    httpTimer.Dispose();
                }

                // Disconnect MQTT if it's already connected
                // Desconecta do broker MQTT caso já exista uma conexão ativa
                if (mClient != null && mClient.IsConnected)
                {
                    mClient.Disconnect();
                }

                // Define as URLs para verificar a existência da aplicação e do container
                string requestName = $"/api/somiod/{applicationName}";
                string requestContainer = "/api/somiod/" + applicationName + "/container/" + containerName;

                // Verifica se a aplicação e o container já existem no servidor
                XDocument applicationExists = GetObject(requestName, client, "application");
                XDocument containerExists = GetObject(requestContainer, client, "container");

                // Cria uma nova aplicação caso ela não exista
                if (applicationExists == null)
                {
                    Middleware.Models.Application appCreated = createApplication(applicationName);
                    if (appCreated != null)
                    {
                        // Atualiza o nome da aplicação
                        applicationName = appCreated.Name;
                    }
                }

                // Cria um novo container caso ele não exista
                if (containerExists == null)
                {
                    Middleware.Models.Containers containerCreated = createContainer(containerName, applicationName);
                    if (containerCreated != null)
                    {
                        // Atualiza o nome do container
                        containerName = containerCreated.Name;
                    }
                }

                // Configurações para o modo HTTP
                if (typeOfOperation.SelectedItem.Equals("HTTP"))
                {
                    // If HTTP is selected, start a timer to periodically check the last data
                    // Cria e inicia um timer para realizar operações periódicas via HTTP
                    httpTimer = new Timer();
                    // Intervalo de 5 segundos
                    httpTimer.Interval = 5000; // 5 seconds interval
                    httpTimer.Tick += (timerSender, timerEvent) =>
                    {
                        HttpOperation(applicationName, containerName);
                    };
                    httpTimer.Start();

                }
                else
                {
                    // Configurações para o modo MQTT
                    if (httpTimer != null && httpTimer.Enabled)
                    {
                        httpTimer.Stop();
                        httpTimer.Dispose();
                    }
                    // If MQTT is selected, connect to Mosquitto
                    // Cria uma notificação associada ao Mosquitto
                    string responseNotification = createNotification(notificationEventType, notificationEndPoint, notificationName, containerName, applicationName);
                    if (!responseNotification.Contains("exists"))
                    {
                        // Conecta ao Mosquitto e gerencia mensagens no tópico especificado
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
                        // Exibe mensagens de erro ou sucesso
                        MessageBox.Show(responseNotification);
                    }
                }

            }
            catch (Exception ex)
            {
                // Trata exceções e exibe uma mensagem de erro ao usuário
                MessageBox.Show($"Could not connect to the server: {ex.Message}");
            }

        }

        private void HttpOperation(string applicationName, string containerName)
        {

            // If HTTP is selected, start a timer to periodically check the last data
            // Cria um timer para executar operações periodicamente
            Timer timer = new Timer();
            // Define o intervalo de 5 segundos
            timer.Interval = 5000; // 5 seconds interval
            timer.Tick += (timerSender, timerEvent) =>
            {
                // Obtém o último registro do container especificado
                string lastData = getLastRecord(applicationName, containerName);
                if (lastData != null)
                {
                    // Check the content and display appropriate message box
                    // Verifica o conteúdo recebido e altera a imagem de acordo
                    if (lastData.Equals("ON"))
                    {
                        // Define imagem de TV ligada
                        pictureBox1.Image = Properties.Resources.television_on1;
                    }
                    else if (lastData.Equals("OFF"))
                    {
                        // Define imagem de TV desligada
                        pictureBox1.Image = Properties.Resources.television_off1;
                    }
                }
                else
                {
                    // Exibe uma mensagem caso não encontre dados
                    MessageBox.Show("No data found");
                }
            };
            // Inicia o timer
            timer.Start();

        }
        private string getLastRecord(string applicationName, string containerName)
        {
            try
            {
                // Criação e execução do GET request
                // Criação e execução de uma requisição GET
                RestRequest request = new RestRequest("api/somiod/" + applicationName + "/" + containerName, Method.Get);
                // Adiciona cabeçalho indicando busca por registros
                request.AddHeader("somiod-locate", "record");
                // Executa a requisição
                RestResponse response = client.Execute(request);

                // Verificar se a resposta é válida
                // Verifica se o recurso não foi encontrado
                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    MessageBox.Show("Resource does not exist");
                    return null;
                }
                // Verifica se a resposta está vazia
                if (string.IsNullOrWhiteSpace(response.Content))
                {
                    MessageBox.Show("No data found in the response.");
                    return null;
                }

                try
                {
                    // Processar o conteúdo como XML
                    // Processa a resposta como XML
                    XDocument xDoc = XDocument.Parse(response.Content);
                    // Obtém o último elemento 'record'
                    XElement lastData = xDoc.Descendants("record").LastOrDefault();

                    if (lastData != null)
                    {
                        // Retorna o valor do elemento 'content'
                        return lastData.Element("content")?.Value;
                    }
                    else
                    {
                        // Exibe uma mensagem se nenhum dado for encontrado no registro
                        MessageBox.Show("No record data found.");
                        return null;
                    }
                }
                catch (System.Xml.XmlException ex)
                {
                    // Exibe uma mensagem caso ocorra erro ao processar o XML
                    MessageBox.Show($"Error parsing XML: {ex.Message}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                // Exibe uma mensagem caso ocorra erro ao se conectar ao servidor
                MessageBox.Show($"Error connecting to server: {ex.Message}");
                return null;
            }
        }



        private void connectToMosquitto(string topic)
        {
            try
            {
                // Tentativa de conexão ao broker Mosquitto
                Console.WriteLine($"Attempting to connect to Mosquitto broker at {endpoint}...");
                // Cria um cliente MQTT com o endpoint especificado
                mClient = new MqttClient(endpoint);
                // Conecta ao broker usando um ID único
                mClient.Connect(Guid.NewGuid().ToString());

                // Verifica se a conexão foi bem-sucedida
                if (!mClient.IsConnected)
                {
                    Console.WriteLine("Failed to connect to Mosquitto broker.");
                    MessageBox.Show("Failed to connect to Mosquitto broker.");
                    // Sai da função caso a conexão falhe
                    return;
                }

                // Conexão bem-sucedida ao broker
                Console.WriteLine("Connected to Mosquitto broker successfully.");
                // Associa o evento de recebimento de mensagens
                mClient.MqttMsgPublishReceived += client_MqttMsgPublishReceived;


                // Inscreve-se no tópico especificado
                Console.WriteLine($"Subscribing to topic: {topic}");
                // Inscrição com QoS nível 2
                mClient.Subscribe(new string[] { topic }, new byte[] { MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE });
                Console.WriteLine($"Subscribed to topic: {topic}");
            }
            catch (Exception ex)
            {
                // Trata exceções e exibe mensagens de erro
                Console.WriteLine($"Error connecting to Mosquitto: {ex.Message}");
                MessageBox.Show($"Error connecting to Mosquitto: {ex.Message}");
            }
        }


        void client_MqttMsgPublishReceived(object sender, MqttMsgPublishEventArgs e)
        {
            // Converte a mensagem recebida do broker para uma string
            string body = Encoding.UTF8.GetString(e.Message);
            Console.WriteLine($"Raw message: {body}");

            // Divide a mensagem em variáveis com base no delimitador ';'
            string[] vars = body.Split(';');
            if (vars.Length != 2)
            {
                // Exibe um erro caso a mensagem não esteja no formato esperado
                MessageBox.Show("Malformed message received");
                return;
            }

            // Extrai o evento e a mensagem da estrutura da mensagem
            // Evento recebido, convertido para minúsculas
            string eventMosquitto = vars[0].ToLower();
            // Conteúdo da mensagem
            string message = vars[1];

            Console.WriteLine($"Event: {eventMosquitto}, Message: {message}");

            // Ignora mensagens cujo evento não corresponda ao evento esperado
            if (!eventMqt.Contains(eventMosquitto))
            {
                Console.WriteLine("Ignoring message: Event does not match.");
                return;
            }

            // Verifica o conteúdo da mensagem para executar ações específicas
            if (message.Equals("ON"))
            {
                // Define a imagem da TV como ligada
                Console.WriteLine("Turning television ON.");
                pictureBox1.Image = Properties.Resources.television_on1;
            }
            else if (message.Equals("OFF"))
            {
                // Define a imagem da TV como desligada
                Console.WriteLine("Turning television OFF.");
                pictureBox1.Image = Properties.Resources.television_off1;
            }
            else
            {
                // Comando desconhecido recebido
                Console.WriteLine("Unknown command received.");
            }
        }


        private Middleware.Models.Application createApplication(string applicationName)
        {
            try
            {
                // Creates the Object Application
                // Cria um objeto do tipo Application
                Middleware.Models.Application application = new Middleware.Models.Application
                {
                    // Define o nome da aplicação
                    Name = applicationName,
                    // Define o tipo como 'application'
                    Res_type = "application"
                };

                // Sends Application to the server
                // Envia o objeto Application para o servidor via POST
                // Define o endpoint e o método HTTP
                var request = new RestRequest("/api/somiod", Method.Post);
                // Adiciona o corpo da requisição no formato XML
                request.AddXmlBody(application);
                // Executa a requisição e processa a resposta
                RestResponse<Middleware.Models.Application> response = client.Execute<Middleware.Models.Application>(request);

                // RestSharp automatically handles XML deserialization
                // Verifica se houve erro durante a execução da requisição
                if (response.ErrorException != null)
                {
                    // Lança a exceção caso um erro tenha ocorrido
                    throw response.ErrorException;
                }
                // Retorna os dados da aplicação criados
                return response.Data;
            }
            catch (Exception ex)
            {
                // Verifica se a mensagem de erro indica que o recurso já existe
                if (ex.Message.Contains("exists"))
                {
                    // Retorna nulo se a aplicação já existir
                    return null;
                }
                // Lança uma exceção genérica em caso de erro
                throw new Exception("Could not create application");
            }
        }

        private Middleware.Models.Containers createContainer(string containerName, string applicationName)
        {
            try
            {
                // Creates the Object container
                // Cria um objeto do tipo Container
                Middleware.Models.Containers container = new Middleware.Models.Containers
                {
                    // Define o nome do container
                    Name = containerName,
                    // Define o tipo como 'container'
                    Res_type = "container"
                };

                // Sends container to the server
                // Envia o objeto Container para o servidor via POST
                // Define o endpoint com o nome da aplicação e o método HTTP
                var request = new RestRequest("/api/somiod/" + applicationName, Method.Post);
                // Adiciona o corpo da requisição no formato XML
                request.AddXmlBody(container);
                // Executa a requisição e processa a resposta
                RestResponse<Middleware.Models.Containers> response = client.Execute<Middleware.Models.Containers>(request);

                // Verifica se houve erro durante a execução da requisição
                if (response.ErrorException != null)
                {
                    // Lança a exceção caso um erro tenha ocorrido
                    throw response.ErrorException;
                }

                // Retorna os dados do container criado
                return response.Data;

            }
            catch (Exception ex)
            {
                // Verifica se a mensagem de erro indica que o recurso já existe
                if (ex.Message.Contains("exists"))
                {
                    // Retorna nulo se o container já existir
                    return null;
                }
                // Lança uma exceção genérica em caso de erro
                throw new Exception("Could not create container");
            }
        }

        private string createNotification(string notificationEventType, string notificationEndPoint, string notificationName, string containerName, string applicationName)
        {
            try
            {
                // Cria um objeto do tipo Notification com os dados fornecidos
                Middleware.Models.Notification notification = new Middleware.Models.Notification
                {
                    // Define o nome da notificação
                    Name = notificationName,
                    // Define o tipo como 'notification'
                    Res_type = "notification",
                    // Define o tipo de evento associado à notificação
                    Event = notificationEventType,
                    // Define o endpoint para onde a notificação será enviada
                    Endpoint = notificationEndPoint
                };

                // Configura uma requisição POST para criar a notificação no servidor
                var request = new RestRequest($"/api/somiod/{applicationName}/{containerName}", Method.Post);
                // Adiciona cabeçalho indicando o tipo de conteúdo
                request.AddHeader("Content-Type", "application/xml");
                // Adiciona o corpo da requisição no formato XML
                request.AddXmlBody(notification);

                // Executa a requisição e processa a resposta
                RestResponse response = client.Execute(request);

                // Verifica se a notificação foi criada com sucesso
                if (response.StatusCode == HttpStatusCode.Created || response.StatusCode == HttpStatusCode.OK)
                {
                    // Retorna mensagem de sucess
                    return "Notification created successfully.";
                }
                else
                {
                    // Retorna mensagem de erro com o status e conteúdo da resposta
                    return $"Error creating notification: {response.StatusCode} - {response.Content}";
                }
            }
            catch (Exception ex)
            {
                // Trata exceções e retorna uma mensagem genérica de erro
                Console.WriteLine($"Exception: {ex.Message}");
                return "Could not create notification.";
            }
        }

        static public XDocument GetObject(string requestUri, RestClient client, string res_type)
        {
            try
            {
                // Creates and Executes a GET request
                // Cria uma requisição GET para obter o recurso no servidor
                RestRequest request = new RestRequest(requestUri, Method.Get);
                // Adiciona um cabeçalho para especificar o tipo de recurso
                request.AddHeader("somiod-locate", res_type);
                // Executa a requisição
                RestResponse response = client.Execute(request);

                // Creates the XDocument
                // Processa o conteúdo da resposta como um documento XML
                XDocument xDoc = XDocument.Parse(response.Content);

                // Shows Status Code
                // Verifica se o recurso não foi encontrado no servidor
                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    // Retorna null caso o recurso não exista
                    return null;
                }
                // Retorna o documento XML processado
                return xDoc;
            }
            catch (Exception)
            {
                // Trata exceções e retorna null caso ocorra algum erro
                return null;
            }
        }
    }
    }

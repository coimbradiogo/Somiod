using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Web.Http;
using System.Xml;
using System.Xml.Linq;
using Middleware.Handler;
using Middleware.Models;
using System.Runtime.InteropServices;

namespace Middleware.Controllers
{

    public class SomiodController : ApiController
    {

        // Define uma string de conexão para o banco de dados, acessando as
        // configurações do projeto
        private readonly string connStr = Properties.Settings.Default.connStr;

        //GET: api/somiod
        [Route("api/somiod")]
        public IHttpActionResult GetAllApplications()
        {

            // Verifica se o cabeçalho "somiod-locate" está presente na requisição
            if (!Request.Headers.Contains("somiod-locate"))
            {
                return BadRequest(); // Retorna erro 400 (Bad Request) se o cabeçalho
                                     // estiver ausente
            }

            // Obtém o valor do cabeçalho "somiod-locate"
            var locateHeaderValue = Request.Headers.GetValues("somiod-locate")?.FirstOrDefault();

            // Verifica se o valor do cabeçalho é "application" (ignorando maiúsculas/minúsculas)
            if (string.IsNullOrEmpty(locateHeaderValue) || !locateHeaderValue.Equals("application", StringComparison.OrdinalIgnoreCase))
            {

                return Unauthorized();
            }

            // Cria uma lista para armazenar as aplicações
            List<Application> apps;

            // Tenta obter todas as aplicações do banco de dados
            try
            {
                // Método que retorna todas as aplicações
                apps = ApplicationHandler.GetAllApplications();
            }
            catch (System.Exception)
            {
                // Retorna erro 400 caso ocorra uma exceção ao buscar as aplicações
                return BadRequest();
            }

            // Retorna a lista de aplicações com status 200 (OK)
            return Ok(apps);
        }

        // Rota para obter uma aplicação específica com base no nome fornecido
        // GET: api/Somiod/5
        [Route("api/somiod/{application_name}")]
        [HttpGet]
        public IHttpActionResult GetApplication(string application_name)
        {
            // Instancia uma variável para armazenar a aplicação
            Application app;

            // Busca a aplicação no banco de dados usando o nome fornecido
            try
            {
                // Método que busca a aplicação
                app = ApplicationHandler.GetApplicationFromDatabase(application_name);
            }
            catch (System.Exception)
            {
                // Retorna erro 400 (Bad Request) em caso de exceção
                return BadRequest();
            }
            // Se a aplicação não for encontrada, retorna erro 404 (Not Found)
            if (app == null)
            {
                return NotFound();
            }

            // Retorna a aplicação encontrada com status 200 (OK)
            return Ok(app);

        }

        // Rota para criar uma nova aplicação
        // POST: api/Somiod
        [Route("api/somiod")]
        [HttpPost]
        public IHttpActionResult PostApplication([FromBody] Application newApplication)
        {
            // Verifica se a aplicação é nula ou se o tipo de recurso (res_type)
            // não é "application"
            if (newApplication == null || newApplication.Res_type != "application")
            {
                // Retorna erro 400 com mensagem personalizada
                return BadRequest("New Application is null or not correct res_type");
            }
            // Insere a nova aplicação no banco de dados
            try
            {
                // Método que insere a aplicação
                ApplicationHandler.PostToDatabase(newApplication);
            }
            catch (System.Exception)
            {
                // Retorna erro 400 caso ocorra uma exceção ao salvar no banco
                return BadRequest();
            }

            // Retorna a aplicação criada com status 201 (Created) e a URL da nova aplicação
            return Created(new Uri(Request.RequestUri, newApplication.Name), newApplication);
        }



        // Rota para atualizar uma aplicação existente
        [Route("api/somiod/{application_name}")]
        [HttpPut]
        public IHttpActionResult PutApplication(string application_name, [FromBody] Application newApplication)
        {
            // Verifica se a aplicação é nula ou se o tipo de recurso (res_type)
            // não é "application"
            if (newApplication == null || newApplication.Res_type != "application")
            {
                // Retorna erro 400 com mensagem personalizada
                return BadRequest("New Application is null or not correct res_type");
            }

            // Declara uma variável para armazenar a aplicação atualizada
            Application app;

            // Tenta atualizar a aplicação no banco de dados
            try
            {
                // Método que atualiza a aplicação
                app = ApplicationHandler.UpdateToDatabase(application_name, newApplication);
            }
            catch (System.Exception)
            {
                // Retorna erro 400 caso ocorra uma exceção ao atualizar no banco
                return BadRequest();
            }
            // Retorna a aplicação atualizada com status 200 (OK)
            return Ok(app);
        }

        // Rota para deletar uma aplicação existente
        [Route("api/somiod/{application_name}")]
        [HttpDelete]
        public IHttpActionResult DeleteApplication(string application_name)
        {
            // Tenta deletar a aplicação no banco de dados
            try
            {
                // Método que deleta a aplicação
                ApplicationHandler.DeleteFromDatabase(application_name);
            }
            catch (System.Exception)
            {
                // Retorna erro 400 com mensagem indicando que a aplicação não foi encontrada
                return BadRequest("No application named " + application_name);
            }
            // Retorna mensagem de sucesso com status 200 (OK)
            return Ok("Deleted");
        }

        // Rota para criar um novo container dentro de uma aplicação
        [Route("api/somiod/{application_name}")]
        [HttpPost]
        public IHttpActionResult PostContainer(string application_name, [FromBody] Models.Containers container)
        {
            // Verifica se o container é nulo ou se o tipo de recurso (res_type)
            // não é "container"
            if (container == null || container.Res_type != "container")
            {
                // Retorna erro 400 com mensagem personalizada
                return BadRequest("Not type container or null");
            }

            // Tenta adicionar o container ao banco de dados
            try
            {
                // Método que insere o container
                ContainerHandler.PostToDatabase(container, application_name);
            }
            catch (Exception)
            {
                // Retorna erro 400 em caso de falha ao inserir o container
                return BadRequest("Failed to create container");
            }
            // Retorna o container criado com status 201 (Created) e a URL do novo recurso
            return Created(new Uri(Request.RequestUri, application_name), container);
        }

        // Rota para obter todos os containers de uma aplicação específica
        [Route("api/somiod/{application_name}/containers")]
        [HttpGet]
        public IHttpActionResult GetAllContainers(string application_name)
        {
            // Verifica se o cabeçalho "somiod-locate" está presente na requisição
            if (!Request.Headers.Contains("somiod-locate"))
            {
                // Retorna erro 400 caso o cabeçalho esteja ausente
                return BadRequest("Does not have container in header");
            }

            // Obtém o valor do cabeçalho "somiod-locate"
            var locateHeaderValue = Request.Headers.GetValues("somiod-locate")?.FirstOrDefault();

            // Verifica se o valor do cabeçalho é "container" 
            if (string.IsNullOrEmpty(locateHeaderValue) || !locateHeaderValue.Equals("container", StringComparison.OrdinalIgnoreCase))
            {
                // Retorna erro 401 (Unauthorized) se o valor for inválido
                return Unauthorized();
            }
            // Declara uma variável para armazenar a lista de containers
            IEnumerable<Models.Containers> containers;

            try
            {
                // Obtém todos os containers da aplicação e armazena-os na lista
                containers = ContainerHandler.GetAllContainers(application_name);
            }
            catch (System.Exception ex)
            {
                // Caso a exceção seja devido à ausência da aplicação, retorna erro 404
                if (ex.Message == "There is no application named  " + application_name)
                {
                    return NotFound();
                }

                // Retorna erro 400 caso ocorra outra exceção
                return BadRequest("Couldnt not retrieve containers");
            }

            // Verifica se a lista de containers está vazia ou nula
            if (containers == null || !containers.Any())
            {
                // Retorna erro 404 caso não existam containers
                return NotFound();
            }
            // Retorna a lista de containers com status 200 (OK)
            return Ok(containers);
        }

        // Rota para deletar um container específico
        [Route("api/somiod/{application_name}/{container_name}")]
        [HttpDelete]
        public IHttpActionResult DeleteContainer(string application_name, string container_name)
        {
            try
            {
                // Tenta deletar o container do banco de dados
                ContainerHandler.DeleteFromDatabase(application_name, container_name);
            }
            catch (System.Exception ex)
            {
                // Retorna erro 400 com a mensagem da exceção em caso de falha
                return BadRequest(ex.Message);
            }
            // Retorna mensagem de sucesso com status 200 (OK)
            return Ok();
        }

        // Rota para atualizar um container específico
        [Route("api/somiod/{application_name}/{container_name}")]
        [HttpPut]
        public IHttpActionResult PutContainer(string application_name, string container_name, [FromBody] Models.Containers newContainer)
        {
            // Verifica se o container enviado é nulo ou se o tipo de recurso (res_type)
            // não é "container"
            if (newContainer == null || newContainer.Res_type != "container")
            {
                // Retorna erro 400 com mensagem personalizada
                return BadRequest("New Application is null or not correct res_type");
            }
            // Verifica se o container existe no banco de dados
            if (ContainerHandler.GetContainerInDatabase(application_name, container_name) == null)
            {
                // Retorna erro 404 caso o container não seja encontrado
                return NotFound();
            }
            // Declara uma variável para armazenar o container atualizado
            Models.Containers container;
            try
            {
                // Atualiza o container no banco de dados
                container = ContainerHandler.PutToDatabase(application_name, container_name, newContainer);

            }
            catch (Exception)
            {
                // Retorna erro 400 em caso de falha na atualização
                return BadRequest("Faild to update container");
            }
            // Retorna o container atualizado com status 200 (OK)
            return Ok(container);

        }

        // Rota para obter um container específico dentro de uma aplicação
        [Route("api/somiod/{application_name}/container/{container_name}")]
        [HttpGet]
        public IHttpActionResult GetContainerFromApplication(string application_name, string container_name)
        {
            // Declaração da variável que armazenará o container
            Models.Containers container;

            try
            {
                // Busca o container no banco de dados associado à aplicação e
                // ao nome do container
                container = ContainerHandler.GetContainerInDatabase(application_name, container_name);

                // Retorna erro 404 se o container não for encontrado
                if (container == null)
                {
                    return NotFound();
                }

                // Retorna o container encontrado com status 200 (OK)
                return Ok(container);
            }

            catch (Exception)
            {
                // Retorna erro 400 (Bad Request) em caso de exceção
                return BadRequest("Unable to get container from" + application_name);
            }
        }

        // Rota para obter um registro específico dentro de um container
        [Route("api/somiod/{application_name}/{container_name}/record/{record_name}")]
        [HttpGet]
        public IHttpActionResult GetRecordFromContainer(string application_name, string container_name, string record_name)
        {
            try
            {
                // Busca o registro no banco de dados com base no nome da aplicação,
                // container e registro
                Record record = RecordHandler.GetRecordByName(application_name, container_name, record_name);

                // Retorna erro 404 se o registro não for encontrado
                if (record == null)
                {
                    return NotFound();
                }

                // Retorna o registro encontrado com status 200 (OK)
                return Ok(record);
            }

            catch (Exception)
            {
                // Retorna erro 400 (Bad Request) em caso de exceção
                return BadRequest("unable to get data");
            }
        }

        // Rota para obter todos os registros de um container
        [Route("api/somiod/{application_name}/{container_name}")]
        [HttpGet]
        public IHttpActionResult GetAllDataFromContainer(string application_name, string container_name)
        {
            // Verifica se o cabeçalho "somiod-locate" está presente na requisição
            if (!Request.Headers.Contains("somiod-locate"))
            {
                // Retorna erro 400 caso o cabeçalho esteja ausente
                return BadRequest("Does not have data in header");
            }

            // Obtém o valor do cabeçalho "somiod-locate"
            var locateHeaderValue = Request.Headers.GetValues("somiod-locate")?.FirstOrDefault();

            // Verifica se o valor do cabeçalho é "record" 
            if (string.IsNullOrEmpty(locateHeaderValue) || !locateHeaderValue.Equals("record", StringComparison.OrdinalIgnoreCase))
            {
                // Retorna erro 401 (Unauthorized) se o valor for inválido
                return Unauthorized();
            }

            // Lista que armazenará os registros encontrados
            List<Record> RecordList;

            try
            {
                // Busca todos os registros no banco de dados associados à
                // aplicação e ao container
                RecordList = RecordHandler.GetAllRecordFromContainer(application_name, container_name);
            }
            catch (Exception ex)
            {
                // Retorna erro 404 se o container não for encontrado
                if (ex.Message == $"No container named {container_name} in application {application_name}")
                {
                    return NotFound();
                }

                // Retorna erro 400 em caso de outra exceção
                return BadRequest("Could not retrieve record");
            }

            // Retorna erro 404 se a lista de registros estiver vazia ou nula
            if (RecordList == null || !RecordList.Any())
            {
                return NotFound();
            }

            // Retorna a lista de registros encontrados com status 200 (OK)
            return Ok(RecordList);
        }


        // Rota para criar um novo registro (record) ou notificação
        // (notification) em um container específico
        [Route("api/somiod/{application_name}/{container_name}")]
        [HttpPost]
        public IHttpActionResult PostRecordOrNotification(string application_name, string container_name, [FromBody] XElement requestRecord)
        {
            // Loga a requisição recebida para fins de depuração
            Console.WriteLine($"Request received: Application = {application_name}, Container = {container_name}");
            Console.WriteLine($"Request body: {requestRecord}");

            // Verifica se o corpo da requisição é nulo
            if (requestRecord == null)
            {
                // Retorna erro 400 se o corpo estiver vazio
                return BadRequest("Request body is empty");
            }

            // Obtém o tipo do recurso (record ou notification) a partir do elemento "res_type"
            string resType = requestRecord.Element("res_type")?.Value;

            // Verifica se o tipo do recurso é inválido ou está ausente
            if (string.IsNullOrEmpty(resType))
            {
                // Retorna erro 400
                return BadRequest("Invalid request format: 'type' element is missing");
            }

            // Decide a operação com base no tipo do recurso
            switch (resType.ToLower())
            {
                case "record":
                    // Tratamento para criar um registro (record)

                    // Obtém o conteúdo do registo
                    var recordContent = requestRecord.Element("content").ToString();

                    // Obtém o nome do registo
                    string recordName = requestRecord.Element("name")?.Value;

                    // Gera um nome único para o registro caso não seja fornecido
                    if (string.IsNullOrEmpty(recordName))
                    {
                        string baseName = "record";
                        string uniqueName = $"{baseName}_{DateTime.Now.Ticks}";
                        recordName = uniqueName.Replace(" ", "_");
                    }

                    if (recordContent != null)
                    {
                        // Perform deserialization of Data model directly
                        Record record;
                        try
                        {
                            // Insere o registro no banco de dados
                            int idInserted = RecordHandler.PostToDatabase(new Record { Content = recordContent }, application_name, container_name, recordName);
                            Console.WriteLine($"Record inserted with ID: {idInserted}");

                            // Recupera o registro recém-inserido
                            record = RecordHandler.GetRecordFromDatabase(application_name, container_name, idInserted);

                            if (record != null)
                            {
                                // Publica o registro no Mosquitto
                                Console.WriteLine("Calling PublishDataToMosquitto...");
                                RecordHandler.PublishDataToMosquitto(application_name, container_name, record, "creation");
                                Console.WriteLine("PublishDataToMosquitto called successfully.");
                            }
                            else
                            {
                                // Retorna erro se o registro não puder ser recuperado
                                // após a inserção
                                Console.WriteLine("Failed to retrieve record. PublishDataToMosquitto not called.");
                                return BadRequest("Error retrieving record after insertion.");
                            }


                        }
                        catch (Exception ex)
                        {
                            // Retorna erro 400 com mensagem de exceção
                            return BadRequest($"Error processing 'record': {ex.Message}");
                        }

                        // Retorna o registro criado com status 201 (Created)
                        return Created(new Uri(Request.RequestUri, $"record/{record.Id}"), record);
                    }
                    break;

                case "notification":
                    // Tratamento para criar uma notificação (notification)

                    // Obtém o nome da notificação
                    string name = requestRecord.Element("name")?.Value;

                    // Obtém o evento associado
                    string Event = requestRecord.Element("event")?.Value;

                    // Obtém o endpoint associado
                    string Endpoint = requestRecord.Element("endpoint")?.Value;

                    // Verifica se os dados da notificação são válidos
                    if (name != null && Event != null && Endpoint != null)
                    {
                        // Perform deserialization of Notification model directly
                        Notification notification;
                        try
                        {
                            // Cria uma instância de Notification e insere no banco de dados
                            notification = new Notification
                            {
                                Name = name,
                                Event = Event,
                                Endpoint = Endpoint

                            };
                            NotificationHandler.PostToDatabase(application_name, container_name, notification);

                            // Publica no Mosquitto após criar a notificação
                            RecordHandler.PublishDataToMosquitto(application_name, container_name, new Record
                            {
                                Content = "Notification Created",
                                Res_type = "record"
                            }, "creation");

                        }
                        catch (Exception ex)
                        {
                            // Retorna erro 400 com mensagem de exceção
                            return BadRequest($"Error processing 'notification': {ex.Message}");
                        }


                        // Retorna mensagem de sucesso com status 200 (OK)
                        return Ok("Notification processed successfully");
                    }
                    break;

                default:
                    // Retorna erro 400 se o tipo do recurso não for "record" ou "notification"
                    return BadRequest("Invalid 'type' value. Supported values are 'record' or 'notification'.");
            }
            // Retorna erro 400 se o conteúdo for inválido ou ausente
            return BadRequest("Invalid or missing content for the specified 'type'.");
        }


        // Rota para deletar um registro específico dentro de um container
        [Route("api/somiod/{application_name}/{container_name}/record/{record_name}")]
        [HttpDelete]
        public IHttpActionResult DeleteRecord(string application_name, string container_name, string record_name)
        {
            try
            {
                //TO DO MOSQUITTO

                // Remove o registro do banco de dados
                RecordHandler.DeleteFromDatabase(application_name, container_name, record_name);

                // Publica uma mensagem no Mosquitto indicando que o registro foi deletado
                RecordHandler.PublishDataToMosquitto(application_name, container_name, new Record(), "deletion");
            }
            catch (System.Exception ex)
            {
                // Retorna erro 400 (Bad Request) com a mensagem da exceção
                return BadRequest(ex.Message);
            }

            // Retorna mensagem de sucesso com status 200 (OK)
            return Ok("Deleted");
        }

        // Rota para deletar uma notificação específica dentro de um container
        [Route("api/somiod/{application_name}/{container_name}/{notification_name}")]
        [HttpDelete]
        public IHttpActionResult DeleteNotification(string application_name, string container_name, string notification_name)
        {
            try
            {
                //TO DO MOSQUITTO

                // Remove a notificação do banco de dados
                NotificationHandler.DeleteFromDatabase(application_name, container_name, notification_name);
                // **Nota: Publicação no Mosquitto para notificações ainda não implementada**
            }
            catch (System.Exception ex)
            {
                // Retorna erro 400 (Bad Request) com a mensagem da exceção
                return BadRequest(ex.Message);
            }

            // Retorna mensagem de sucesso com status 200 (OK)
            return Ok("Deleted");
        }

        // Rota para obter uma notificação específica dentro de um container
        [Route("api/somiod/{application_name}/{container_name}/{notification_name}")]
        [HttpGet]
        public IHttpActionResult GetNotificationFromDatabase(string application_name, string container_name, string notification_name)
        {
            // Variável para armazenar a notificação encontrada
            Notification notification;

            try
            {
                // Busca a notificação no banco de dados pelo nome
                notification = NotificationHandler.GetNotificationFromDatabase(application_name, container_name, notification_name);

                // Retorna erro 404 se a notificação não for encontrada
                if (notification == null)
                {
                    return NotFound();
                }

                // Retorna a notificação encontrada com status 200 (OK)
                return Ok(notification);
            }

            catch (Exception)
            {
                // Retorna erro 400 (Bad Request) em caso de exceção
                return BadRequest("Unable to get notification");
            }
        }
    }
}
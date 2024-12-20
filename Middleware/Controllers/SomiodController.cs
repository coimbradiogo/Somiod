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

        private readonly string connStr = Properties.Settings.Default.connStr;

        //GET: api/somiod
        [Route("api/somiod")]
        public IHttpActionResult GetAllApplications()
        {

            //Verify if it has a header
            if (!Request.Headers.Contains("somiod-locate"))
            {
                return BadRequest();
            }

            var locateHeaderValue = Request.Headers.GetValues("somiod-locate")?.FirstOrDefault();

            //Verify if the header is corresponding to application
            if (string.IsNullOrEmpty(locateHeaderValue) || !locateHeaderValue.Equals("application", StringComparison.OrdinalIgnoreCase))
            {

                return Unauthorized();
            }
            //Creates list of Apps
            List<Application> apps;

            //Gets all Apps
            try
            {
                apps = ApplicationHandler.GetAllApplications();
            }
            catch (System.Exception)
            {
                return BadRequest();
            }

            return Ok(apps);
        }

        // GET: api/Somiod/5
        [Route("api/somiod/{application_name}")]
        [HttpGet]
        public IHttpActionResult GetApplication(string application_name)
        {
            //Istances a App
            Application app;

            //Gets the App and returns it
            try
            {
                app = ApplicationHandler.GetApplicationFromDatabase(application_name);
            }
            catch (System.Exception)
            {
                return BadRequest();
            }
            if (app == null)
            {
                return NotFound();
            }

            return Ok(app);

        }

        // POST: api/Somiod
        [Route("api/somiod")]
        [HttpPost]
        public IHttpActionResult PostApplication([FromBody] Application newApplication)
        {
            //Checks if the Application is null or if the res_type is application
            if (newApplication == null || newApplication.Res_type != "application")
            {
                return BadRequest("New Application is null or not correct res_type");
            }
            //Posts to DB
            try
            {
                ApplicationHandler.PostToDatabase(newApplication);
            }
            catch (System.Exception)
            {
                return BadRequest();
            }

            return Created(new Uri(Request.RequestUri, newApplication.Name), newApplication);
        }




        [Route("api/somiod/{application_name}")]
        [HttpPut]
        public IHttpActionResult PutApplication(string application_name, [FromBody] Application newApplication)
        {
            //Checks if the Application is null or if the res_type is application
            if (newApplication == null || newApplication.Res_type != "application")
            {
                return BadRequest("New Application is null or not correct res_type");
            }
            //Instances an App
            Application app;
            //Updates the application
            try
            {
                app = ApplicationHandler.UpdateToDatabase(application_name, newApplication);
            }
            catch (System.Exception)
            {
                return BadRequest();
            }
            return Ok(app);
        }

        [Route("api/somiod/{application_name}")]
        [HttpDelete]
        public IHttpActionResult DeleteApplication(string application_name)
        {
            //Deletes Application if it exists
            try
            {
                ApplicationHandler.DeleteFromDatabase(application_name);
            }
            catch (System.Exception)
            {
                return BadRequest("No application named " + application_name);
            }
            return Ok("Deleted");
        }

        [Route("api/somiod/{application_name}")]
        [HttpPost]
        public IHttpActionResult PostContainer(string application_name, [FromBody] Models.Containers container)
        {
            //Checks if container is null or if res_type is container
            if (container == null || container.Res_type != "container")
            {
                return BadRequest("Not type container or null");
            }
            //Posts do DB the container
            try
            {
                ContainerHandler.PostToDatabase(container, application_name);
            }
            catch (Exception)
            {
                return BadRequest("Failed to create container");
            }
            return Created(new Uri(Request.RequestUri, application_name), container);
        }

        [Route("api/somiod/{application_name}/containers")]
        [HttpGet]
        public IHttpActionResult GetAllContainers(string application_name)
        {
            //Verify if it has a header
            if (!Request.Headers.Contains("somiod-locate"))
            {
                return BadRequest("Does not have container in header");
            }

            var locateHeaderValue = Request.Headers.GetValues("somiod-locate")?.FirstOrDefault();

            //Verify if the header is null or has the "container" 
            if (string.IsNullOrEmpty(locateHeaderValue) || !locateHeaderValue.Equals("container", StringComparison.OrdinalIgnoreCase))
            {

                return Unauthorized();
            }
            //Creates a list of containers
            IEnumerable<Models.Containers> containers;

            try
            {
                //Gets all containers and stores in the list
                containers = ContainerHandler.GetAllContainers(application_name);
            }
            catch (System.Exception ex)
            {
                //If the exception message is this. Reason - No app with name
                if (ex.Message == "There is no application named  " + application_name)
                {
                    return NotFound();
                }

                return BadRequest("Couldnt not retrieve containers");
            }
            //checks if containers is null else return it
            if (containers == null || !containers.Any())
            {
                return NotFound();
            }
            return Ok(containers);
        }

        [Route("api/somiod/{application_name}/{container_name}")]
        [HttpDelete]
        public IHttpActionResult DeleteContainer(string application_name, string container_name)
        {
            try
            {
                ContainerHandler.DeleteFromDatabase(application_name, container_name);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok();
        }

        [Route("api/somiod/{application_name}/{container_name}")]
        [HttpPut]
        public IHttpActionResult PutContainer(string application_name, string container_name, [FromBody] Models.Containers newContainer)
        {
            //Checks if the new container is null and res_type container
            if (newContainer == null || newContainer.Res_type != "container")
            {
                return BadRequest("New Application is null or not correct res_type");
            }
            //Checks if the container exists
            if (ContainerHandler.GetContainerInDatabase(application_name, container_name) == null)
            {
                return NotFound();
            }
            //Updates the container
            Models.Containers container;
            try
            {
                container = ContainerHandler.PutToDatabase(application_name, container_name, newContainer);

            }
            catch (Exception)
            {
                return BadRequest("Faild to update container");
            }
            return Ok(container);

        }
        [Route("api/somiod/{application_name}/container/{container_name}")]
        [HttpGet]
        public IHttpActionResult GetContainerFromApplication(string application_name, string container_name)
        {
            Models.Containers container;

            try
            {
                container = ContainerHandler.GetContainerInDatabase(application_name, container_name);

                if (container == null)
                {
                    return NotFound();
                }

                return Ok(container);
            }

            catch (Exception)
            {
                return BadRequest("Unable to get container from" + application_name);
            }
        }
        [Route("api/somiod/{application_name}/{container_name}/record/{record_name}")]
        [HttpGet]
        public IHttpActionResult GetRecordFromContainer(string application_name, string container_name, string record_name)
        {
            try
            {
                Record record = RecordHandler.GetRecordByName(application_name, container_name, record_name);

                if (record == null)
                {
                    return NotFound();
                }

                return Ok(record);
            }

            catch (Exception)
            {
                return BadRequest("unable to get data");
            }
        }

        [Route("api/somiod/{application_name}/{container_name}")]
        [HttpGet]
        public IHttpActionResult GetAllDataFromContainer(string application_name, string container_name)
        {
            // Verify if it has a header
            if (!Request.Headers.Contains("somiod-locate"))
            {
                return BadRequest("Does not have data in header");
            }

            var locateHeaderValue = Request.Headers.GetValues("somiod-locate")?.FirstOrDefault();

            // Verify if the header is null or has the "record" 
            if (string.IsNullOrEmpty(locateHeaderValue) || !locateHeaderValue.Equals("record", StringComparison.OrdinalIgnoreCase))
            {
                return Unauthorized();
            }

            List<Record> RecordList;

            try
            {
                RecordList = RecordHandler.GetAllRecordFromContainer(application_name, container_name);
            }
            catch (Exception ex)
            {
                if (ex.Message == $"No container named {container_name} in application {application_name}")
                {
                    return NotFound();
                }

                return BadRequest("Could not retrieve record");
            }

            if (RecordList == null || !RecordList.Any())
            {
                return NotFound();
            }
            return Ok(RecordList);
        }


        [Route("api/somiod/{application_name}/{container_name}")]
        [HttpPost]
        public IHttpActionResult PostRecordOrNotification(string application_name, string container_name, [FromBody] XElement requestRecord)
        {
            Console.WriteLine($"Request received: Application = {application_name}, Container = {container_name}");
            Console.WriteLine($"Request body: {requestRecord}");
            if (requestRecord == null)
            {
                return BadRequest("Request body is empty");
            }

            string resType = requestRecord.Element("res_type")?.Value;

            if (string.IsNullOrEmpty(resType))
            {
                return BadRequest("Invalid request format: 'type' element is missing");
            }

            switch (resType.ToLower())
            {
                case "record":
                    // Handle 'record'
                    var recordContent = requestRecord.Element("content").ToString();
                    string recordName = requestRecord.Element("name")?.Value;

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
                            int idInserted = RecordHandler.PostToDatabase(new Record { Content = recordContent }, application_name, container_name, recordName);
                            Console.WriteLine($"Record inserted with ID: {idInserted}");

                            record = RecordHandler.GetRecordFromDatabase(application_name, container_name, idInserted);

                            if (record != null)
                            {
                                Console.WriteLine("Calling PublishDataToMosquitto...");
                                RecordHandler.PublishDataToMosquitto(application_name, container_name, record, "creation");
                                Console.WriteLine("PublishDataToMosquitto called successfully.");
                            }
                            else
                            {
                                Console.WriteLine("Failed to retrieve record. PublishDataToMosquitto not called.");
                                return BadRequest("Error retrieving record after insertion.");
                            }


                        }
                        catch (Exception ex)
                        {
                            return BadRequest($"Error processing 'record': {ex.Message}");
                        }


                        return Created(new Uri(Request.RequestUri, $"record/{record.Id}"), record);
                    }
                    break;

                case "notification":
                    // Handle 'notification'
                    string name = requestRecord.Element("name")?.Value;
                    string Event = requestRecord.Element("event")?.Value;
                    string Endpoint = requestRecord.Element("endpoint")?.Value;
                    if (name != null && Event != null && Endpoint != null)
                    {
                        // Perform deserialization of Notification model directly
                        Notification notification;
                        try
                        {
                            notification = new Notification
                            {
                                Name = name,
                                Event = Event,
                                Endpoint = Endpoint

                            };
                            NotificationHandler.PostToDatabase(application_name, container_name, notification);

                            // Publicar no Mosquitto após criar a notificação
                            RecordHandler.PublishDataToMosquitto(application_name, container_name, new Record
                            {
                                Content = "Notification Created",
                                Res_type = "record"
                            }, "creation");

                        }
                        catch (Exception ex)
                        {
                            return BadRequest($"Error processing 'notification': {ex.Message}");
                        }



                        return Ok("Notification processed successfully");
                    }
                    break;

                default:
                    return BadRequest("Invalid 'type' value. Supported values are 'record' or 'notification'.");
            }

            return BadRequest("Invalid or missing content for the specified 'type'.");
        }

        [Route("api/somiod/{application_name}/{container_name}/record/{record_name}")]
        [HttpDelete]
        public IHttpActionResult DeleteRecord(string application_name, string container_name, string record_name)
        {
            try
            {
                //TO DO MOSQUITTO
                RecordHandler.DeleteFromDatabase(application_name, container_name, record_name);
                RecordHandler.PublishDataToMosquitto(application_name, container_name, new Record(), "deletion");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

            return Ok("Deleted");
        }

        [Route("api/somiod/{application_name}/{container_name}/{notification_name}")]
        [HttpDelete]
        public IHttpActionResult DeleteNotification(string application_name, string container_name, string notification_name)
        {
            try
            {
                //TO DO MOSQUITTO
                NotificationHandler.DeleteFromDatabase(application_name, container_name, notification_name);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

            return Ok("Deleted");
        }
        [Route("api/somiod/{application_name}/{container_name}/{notification_name}")]
        [HttpGet]
        public IHttpActionResult GetNotificationFromDatabase(string application_name, string container_name, string notification_name)
        {

            Notification notification;

            try
            {
                notification = NotificationHandler.GetNotificationFromDatabase(application_name, container_name, notification_name);

                if (notification == null)
                {
                    return NotFound();
                }

                return Ok(notification);
            }

            catch (Exception)
            {
                return BadRequest("Unable to get notification");
            }
        }
    }
}
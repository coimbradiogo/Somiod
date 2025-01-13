using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Serialization;

// Modela notificações configuráveis dentro de containers

namespace Middleware.Models
{
    [XmlRoot("notification")]
    public class Notification
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("creation_dt")]
        public DateTime Creation_datetime { get; set; }
        [XmlElement("parent")]
        public int Parent { get; set; }
        [XmlElement("event")]
        public string Event { get; set; }
        [XmlElement("endpoint")]
        public string Endpoint { get; set; }
        [XmlElement("res_type")]
        public string Res_type { get; set; }
        [XmlElement("enabled")]
        public string Enabled { get; set; }
    }
}
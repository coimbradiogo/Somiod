using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Serialization;

// Modela entradas de dados em um container, permitindo o armazenamento estruturado

namespace Middleware.Models
{
    [XmlRoot("record")]
    public class Record
    {
        [XmlElement("id")]
        public int Id { get; set; }

        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("content")]
        public string Content { get; set; }
        [XmlElement("creation_dt")]
        public DateTime Creation_dt { get; set; }
        [XmlElement("parent")]
        public int Parent { get; set; }
        [XmlElement("res_type")]
        public string Res_type { get; set; }
    }
}
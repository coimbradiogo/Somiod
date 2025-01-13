using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Serialization;

// Modela containers dentro de uma aplicação, permitindo a organização de registos

namespace Middleware.Models
{
    [XmlRoot("container")]
    public class Containers
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("res_type")]
        public string Res_type { get; set; }
        [XmlElement("parent")]
        public int Parent { get; set; }
        [XmlElement("creation_dt")]
        public DateTime Creation_dt { get; set; }

        [XmlElement("record")]
        public List<Record> Record { get; set; }
    }
}
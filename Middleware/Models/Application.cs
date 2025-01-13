using System.Xml.Serialization;
using System;

// Modela as propriedades de uma aplicação e é serializável em XML para troca de dados

namespace Middleware.Models
{
[XmlRoot("application")]
public class Application
{
    [XmlElement("id")]
    public int Id { get; set; }
    [XmlElement("name")]
    public string Name { get; set; }
    [XmlElement("creation_dt")]
    public DateTime Creation_dt { get; set; }
    [XmlElement("res_type")]
    public string Res_type { get; set; }
}
}
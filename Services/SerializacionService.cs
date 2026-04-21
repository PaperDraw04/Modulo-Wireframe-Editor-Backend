using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using wireframe_api.Models;

namespace wireframe_api.Services;

public class Utf8StringWriter : StringWriter
{
    public override Encoding Encoding => new UTF8Encoding(false);
}

public interface ISerializacionService
{
    string ToXml(Proyecto proyecto);
}

public class SerializacionService : ISerializacionService
{
    public string ToXml(Proyecto proyecto)
    {
        var namespaces = new XmlSerializerNamespaces();
        namespaces.Add("x", "http://agile.uci.cu/wireframe"); // Add with prefix

        var wrapper = new WireframeXmlWrapper
        {
            Metadata = new MetadataType
            {
                Id = proyecto.Id,
                Nombre = proyecto.Nombre,
                TipoDispositivo = proyecto.TipoDispositivo.ToString(),
                CreadoEn = XmlConvert.ToString(proyecto.CreadoEn, XmlDateTimeSerializationMode.Utc),
                ModificadoEn = XmlConvert.ToString(proyecto.ModificadoEn, XmlDateTimeSerializationMode.Utc)
            },
            Componentes = new ComponentesXmlType
            {
                Componente = proyecto.Componentes.Select(c => new ComponenteType
                {
                    Id = c.Id,
                    Tipo = c.Tipo.ToString(),
                    X = c.Posicion.X,
                    Y = c.Posicion.Y,
                    Width = c.Dimension.Width,
                    Height = c.Dimension.Height,
                    Etiqueta = c.Etiqueta,
                    RequisitoVinculado = c.RequisitoVinculado
                }).ToList()
            }
        };

        var serializer = new XmlSerializer(typeof(WireframeXmlWrapper));
        
        // Use StringWriter to get the XML content, then manually prepend declaration
        using var stringWriter = new Utf8StringWriter();
        var settings = new XmlWriterSettings
        {
            Indent = true,
            OmitXmlDeclaration = true
        };
        
        using var xmlWriter = XmlWriter.Create(stringWriter, settings);
        serializer.Serialize(xmlWriter, wrapper, namespaces);
        var xmlContent = stringWriter.ToString();
        
        // Replace the prefixed namespace with default namespace in output
        xmlContent = xmlContent.Replace("xmlns:x=\"http://agile.uci.cu/wireframe\"", "xmlns=\"http://agile.uci.cu/wireframe\"");
        
        // Ensure componentes element is present even when empty
        // Debug: For empty components, manually add the element
        if (proyecto.Componentes.Count == 0)
        {
            // Insert before </wireframe> closing tag
            xmlContent = xmlContent.Replace("</wireframe>", "<componentes></componentes></wireframe>");
        }
        else if (!xmlContent.Contains("<componentes>") && !xmlContent.Contains("<componentes "))
        {
            // Insert before </wireframe> closing tag
            xmlContent = xmlContent.Replace("</wireframe>", "<componentes></componentes></wireframe>");
        }
        
        // Manually add declaration with uppercase UTF-8
        return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + xmlContent;
    }
}

// XML Serialization DTOs
[XmlRoot("wireframe")]
public class WireframeXmlWrapper
{
    [XmlElement("metadata")]
    public MetadataType Metadata { get; set; } = new();

    [XmlElement("componentes")]
    public ComponentesXmlType Componentes { get; set; } = new();
}

[XmlType("componentes")]
public class ComponentesXmlType
{
    [XmlElement("componente")]
    public List<ComponenteType> Componente { get; set; } = new();
}

public class MetadataType
{
    [XmlElement("id")]
    public string Id { get; set; } = string.Empty;

    [XmlElement("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [XmlElement("tipoDispositivo")]
    public string TipoDispositivo { get; set; } = string.Empty;

    [XmlElement("creadoEn")]
    public string CreadoEn { get; set; } = string.Empty;

    [XmlElement("modificadoEn")]
    public string ModificadoEn { get; set; } = string.Empty;
}

public class ComponenteType
{
    [XmlAttribute("id")]
    public string Id { get; set; } = string.Empty;

    [XmlAttribute("tipo")]
    public string Tipo { get; set; } = string.Empty;

    [XmlAttribute("x")]
    public int X { get; set; }

    [XmlAttribute("y")]
    public int Y { get; set; }

    [XmlAttribute("width")]
    public int Width { get; set; }

    [XmlAttribute("height")]
    public int Height { get; set; }

    [XmlElement("etiqueta")]
    public string? Etiqueta { get; set; }

    [XmlElement("requisitoVinculado")]
    public string? RequisitoVinculado { get; set; }
}

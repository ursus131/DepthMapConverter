
using System;
using System.Globalization;
using System.IO;
using System.Xml;
using DepthMapConverter.Models;

namespace DepthMapConverter.Export
{
    public class AmfExporter
    {
        public void Export(Mesh mesh, string filePath)
        {
            if (mesh == null)
                throw new ArgumentNullException(nameof(mesh));

            if (mesh.Points.Count == 0 ||
                mesh.Polygons.Count == 0)
            {
                throw new Exception(
                    "Модель не содержит вершин или треугольников.");
            }

            XmlWriterSettings settings = new XmlWriterSettings
            {
                Indent = true,
                IndentChars = "  ",
                Encoding = System.Text.Encoding.UTF8
            };

            using XmlWriter writer =
                XmlWriter.Create(filePath, settings);

            writer.WriteStartDocument();

            // Корневой элемент AMF
            writer.WriteStartElement("amf");
            writer.WriteAttributeString("unit", "millimeter");
            writer.WriteAttributeString("version", "1.1");

            // Объект модели
            writer.WriteStartElement("object");
            writer.WriteAttributeString("id", "0");

            writer.WriteElementString("name", "DepthMap_14");

            // Геометрия
            writer.WriteStartElement("mesh");

            // Список вершин
            writer.WriteStartElement("vertices");

            foreach (var point in mesh.Points)
            {
                writer.WriteStartElement("vertex");
                writer.WriteStartElement("coordinates");

                writer.WriteElementString(
                    "x",
                    point.X.ToString(CultureInfo.InvariantCulture));

                writer.WriteElementString(
                    "y",
                    point.Y.ToString(CultureInfo.InvariantCulture));

                writer.WriteElementString(
                    "z",
                    point.Z.ToString(CultureInfo.InvariantCulture));

                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            writer.WriteEndElement();

            // Список треугольников
            writer.WriteStartElement("volume");
            writer.WriteAttributeString("materialid", "1");

            foreach (var polygon in mesh.Polygons)
            {
                if (polygon.A < 0 ||
                    polygon.B < 0 ||
                    polygon.C < 0 ||
                    polygon.A >= mesh.Points.Count ||
                    polygon.B >= mesh.Points.Count ||
                    polygon.C >= mesh.Points.Count)
                {
                    throw new Exception(
                        "Обнаружен некорректный индекс вершины.");
                }

                writer.WriteStartElement("triangle");

                writer.WriteElementString(
                    "v1",
                    polygon.A.ToString(CultureInfo.InvariantCulture));

                writer.WriteElementString(
                    "v2",
                    polygon.B.ToString(CultureInfo.InvariantCulture));

                writer.WriteElementString(
                    "v3",
                    polygon.C.ToString(CultureInfo.InvariantCulture));

                writer.WriteEndElement();
            }

            writer.WriteEndElement();

            writer.WriteEndElement();
            writer.WriteEndElement();

            // Материал
            writer.WriteStartElement("material");
            writer.WriteAttributeString("id", "1");

            writer.WriteStartElement("metadata");
            writer.WriteAttributeString("type", "name");
            writer.WriteString("Default material");
            writer.WriteEndElement();

            writer.WriteStartElement("color");
            writer.WriteElementString("r", "0.2");
            writer.WriteElementString("g", "0.7");
            writer.WriteElementString("b", "0.9");
            writer.WriteElementString("a", "1");
            writer.WriteEndElement();

            writer.WriteEndElement();

            writer.WriteEndElement();

            writer.WriteEndDocument();
        }
    }
}

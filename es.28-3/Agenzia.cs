using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Xml.Serialization;

namespace es._28_3
{
    public class Agenzia
    {
        public List<Immobile> Immobili { get; set; }

        public Agenzia() { }

        public void AggiungiImmobile(Immobile immobileDaAggiungere)
        {
            foreach (var immobile in Immobili)
            {
                if (immobile.IdAlfanumerico == immobileDaAggiungere.IdAlfanumerico)
                {
                    throw new Exception("Questo immobile è gia nella lista");
                }
            }
            Immobili.Add(immobileDaAggiungere);
        }

        public string CercaImmobile(System.Guid idImmobile)
        {
            foreach (var immobile in Immobili)
            {
                if (immobile.IdAlfanumerico == idImmobile)
                {
                    return immobile.ToString();
                }
            }
            throw new Exception("L'immobile non è nella lista");
        }

        public void SerializzaXml(string pathFile)
        {
            var serializer = new XmlSerializer(typeof(Agenzia));
            var writer = new StreamWriter(pathFile);

            serializer.Serialize(writer, this);
            writer.Close();
        }

        public static Agenzia DeserializzaXml(string pathFile)
        {
            if (!File.Exists(pathFile))
            {
                throw new FileNotFoundException("Il file da deserializzare non è stato trovato");
            }

            var serializer = new XmlSerializer(typeof(Agenzia));
            var reader = new StreamReader(pathFile);

            return (Agenzia)serializer.Deserialize(reader);
        }

        public void SerializzaJson(string pathFile)
        {
            string outputJson = JsonSerializer.Serialize(this, new JsonSerializerOptions() { WriteIndented = true });
            File.WriteAllText(pathFile, outputJson);
        }

        public static Agenzia DeserializzaJson(string pathFile)
        {
            if (!File.Exists(pathFile))
            {
                throw new FileNotFoundException("Il file da deserializzare non è stato trovato");
            }

            string fileJson = File.ReadAllText(pathFile);

            return (Agenzia)JsonSerializer.Deserialize(fileJson, typeof(Agenzia));
        }
    }
}
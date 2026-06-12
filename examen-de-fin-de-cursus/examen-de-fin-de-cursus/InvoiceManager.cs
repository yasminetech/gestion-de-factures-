using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace examen_de_fin_de_cursus
{
    public class InvoiceManager
    {
        private static readonly string FilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "invoices.xml");
        public List<Invoice> Invoices { get; private set; }

        public InvoiceManager()
        {
            Invoices = new List<Invoice>();
            Load();
        }

        public void Add(Invoice invoice)
        {
            Invoices.Add(invoice);
            Save();
        }

        public void Update(string oldNumber, Invoice updatedInvoice)
        {
            var index = Invoices.FindIndex(i => i.Number == oldNumber);
            if (index != -1)
            {
                Invoices[index] = updatedInvoice;
                Save();
            }
        }

        public void Delete(string number)
        {
            var invoice = Invoices.Find(i => i.Number == number);
            if (invoice != null)
            {
                Invoices.Remove(invoice);
                Save();
            }
        }

        public void Save()
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<Invoice>));
                using (StreamWriter writer = new StreamWriter(FilePath))
                {
                    serializer.Serialize(writer, Invoices);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving invoices: " + ex.Message);
            }
        }

        public void Load()
        {
            if (File.Exists(FilePath))
            {
                try
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(List<Invoice>));
                    using (StreamReader reader = new StreamReader(FilePath))
                    {
                        Invoices = (List<Invoice>)serializer.Deserialize(reader);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error loading invoices: " + ex.Message);
                    Invoices = new List<Invoice>();
                }
            }
        }
    }
}

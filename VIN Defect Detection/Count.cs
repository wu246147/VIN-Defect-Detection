using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using System.Runtime.InteropServices;
using System.IO;
using System.Xml.Serialization;

namespace VIN_Defect_Detection
{
    static class CountData
    {
        static public Dictionary<string, Count> LoadCountData()
        {
            List<Count> counts = new List<Count>();
            if (File.Exists("Data\\Count.xml"))
            {
                XmlSerializer xl = new XmlSerializer(counts.GetType());
                using (FileStream stream = new FileStream("Data\\Count.xml", FileMode.Open))
                {
                    try
                    {
                        counts = (List<Count>)xl.Deserialize(stream);
                    }
                    catch { }
                    //stream.Close();
                }
            }
            Dictionary<string, Count> keyCounts = new Dictionary<string, Count>();
            foreach (var item in counts)
            {
                keyCounts.Add(item.Name, item);
            }
            return keyCounts;
        }
        static public void SaveCountData(Dictionary<string, Count> keyCounts)
        {
            List<Count> counts = new List<Count>();
            foreach (var item in keyCounts.Values)
            {
                counts.Add(item);
            }
            XmlSerializer xs = new XmlSerializer(counts.GetType());
            if (Directory.Exists("Data")) Directory.CreateDirectory("Data");
            using (FileStream stream = new FileStream("Data\\Count.xml", FileMode.Create))
            {
                xs.Serialize(stream, counts);
                //stream.Close();
            }
        }
    }
    public class Count
    {
        public Count() { }
        public Count(string name) { this.Name = name; }

        public string Name = "";
        public int TotalCount = 0;
        public int OKCount = 0;
        public int NGCount = 0;
        public double OKPercent = 0;
    }

}

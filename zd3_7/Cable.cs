using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd3_7
{
    public class Cable
    {
        public string Type { get; set; }
        public int CoreCount { get; set; }
        public double Diameter { get; set; }
        public string Manufacter { get; set; }
        public double Length { get; set; }

        public Cable(string type, int corecount, double diameter, string manufacter, double length)
        {
            Type = type;
            CoreCount = corecount;
            Diameter = diameter;
            Manufacter = manufacter;
            Length = length;
        }
        public Cable()
        {
            Type = "Неведомо";
            CoreCount = 0;
            Diameter = 0;
            Manufacter = "Неведомо";
            Length = 0;
        }
        public virtual  double CalculateQuality()
        {
            if (CoreCount == 0)
                return 0;
            return Diameter / CoreCount;
        }
        /*public virtual string GetInfo()
        {
            return $"Тип: {Type}\n" + $"Количество жил:{CoreCount} \n" + $"Диаметр: {Diameter:F2}\n" + $"Производитель: {Manufacter}\n" + $"Длина: {Length:F2}\n" + $"Качество (Q): {CalculateQuality():F3}";
        }*/
        //Методы для добавления (Перегрузки)
        public static bool AddCable(ref List<Cable> collection, Cable cable)
        {
            if (collection == null || cable == null)
                return false;

            collection.Add(cable);
            return true;
        }

        public static bool AddCable(ref List<Cable> collection, string type, int coreCount,
                                    double diameter, string manufacturer, double length)
        {
            if (collection == null)
                return false;

            var cable = new Cable(type, coreCount, diameter, manufacturer, length);
            collection.Add(cable);
            return true;
        }

        // Методы для удаления (перегрузки)
        public static bool RemoveCable(ref List<Cable> collection, Cable cable)
        {
            if (collection == null || cable == null)
                return false;

            return collection.Remove(cable);
        }

        public static bool RemoveCable(ref List<Cable> collection, int index)
        {
            if (collection == null || index < 0 || index >= collection.Count)
                return false;

            collection.RemoveAt(index);
            return true;
        }
        public string Info => GetInfo();
        public virtual string GetInfo()
        {
            return $"Тип: {Type}\n" + $"Количество жил:{CoreCount} \n" + $"Диаметр: {Diameter:F2}\n" + $"Производитель: {Manufacter}\n" + $"Длина: {Length:F2}\n" + $"Качество (Q): {CalculateQuality():F3}";
        }
    }
}

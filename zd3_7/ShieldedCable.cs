using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd3_7
{
    public class ShieldedCable : Cable
    {
        public bool HasBraid { get; set; }

        public string BraidMaterial { get; set; }
        public double ShieldingEffectiveness { get; set; }

        // Конструктор
        public ShieldedCable(string type, int coreCount, double diameter, string manufacturer, double length, bool hasbraid, string braidmaterial, double shieldingeffectiveness) : base(type, coreCount, diameter, manufacturer, length)
        {
            HasBraid = hasbraid;
            BraidMaterial = braidmaterial;
            ShieldingEffectiveness = shieldingeffectiveness;
        }

        // Конструктор по умолчанию
        public ShieldedCable() : base()
        {
            HasBraid = false;
            BraidMaterial = "Отсутствует";
            ShieldingEffectiveness = 0;
        }

        // Перекрытие функции качества Qp
        public override double CalculateQuality()
        {
            double q = base.CalculateQuality();

            if (HasBraid)
                return 2 * q;
            else
                return 0.7 * q;
        }

        // Переопределение вывода информации
        public override string GetInfo()
        {
            return base.GetInfo() + $"\nНаличие оплетки: {(HasBraid ? "Да" : "Нет")}\n" + $"Материал оплетки: {BraidMaterial}\n" + $"Эффективность экранирования: {ShieldingEffectiveness:F1} дБ\n" + $"Качество (Qp): {CalculateQuality():F3}";
        }
    }
}

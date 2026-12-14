namespace AgroManagerERP.Helpers
{
    /// <summary>Вхідні дані калькулятора витрат (усі значення — decimal).</summary>
    public class CostInput
    {
        public decimal Area;            // площа обробки, га
        public decimal SeedRate;        // норма висіву, кг/га
        public decimal FertRate;        // норма внесення добрив, кг/га
        public decimal FuelRate;        // норма витрати пального, л/га
        public decimal SeedPrice;       // ціна насіння за одиницю
        public decimal FertPrice;       // ціна добрив за одиницю
        public decimal FuelPrice;       // ціна пального за літр
        public decimal MachineTariff;   // вартість використання техніки, грн/га
        public decimal OtherCost;       // інші витрати, грн
    }

    /// <summary>Результат розрахунку.</summary>
    public class CostResult
    {
        public decimal SeedQty, FertQty, FuelQty;
        public decimal SeedCost, FertCost, FuelCost, MachineCost, OtherCost;
        public decimal Total;
    }

    /// <summary>
    /// Калькулятор витрат на роботу. Формули із завдання курсової роботи.
    /// </summary>
    public static class CostCalculator
    {
        public static CostResult Calculate(CostInput input)
        {
            CostResult result = new CostResult();

            // Кількість = площа × норма на гектар
            result.SeedQty = input.Area * input.SeedRate;
            result.FertQty = input.Area * input.FertRate;
            result.FuelQty = input.Area * input.FuelRate;

            // Вартість матеріалу = кількість × ціна за одиницю
            result.SeedCost = result.SeedQty * input.SeedPrice;
            result.FertCost = result.FertQty * input.FertPrice;
            result.FuelCost = result.FuelQty * input.FuelPrice;

            // Вартість техніки = площа обробки × тариф на гектар
            result.MachineCost = input.Area * input.MachineTariff;
            result.OtherCost = input.OtherCost;

            result.Total = result.SeedCost + result.FertCost + result.FuelCost + result.MachineCost + result.OtherCost;
            return result;
        }
    }
}

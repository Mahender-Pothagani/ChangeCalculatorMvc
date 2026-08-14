namespace ChangeCalculatorMvc.Services
{
    public class ChangeCalculatorService
    {
        public List<string> CalculateChange(decimal amountGiven, decimal productPrice)
        {
            var denominations = new List<(int Pence, string Name)>
            {
                (5000, "£50"),
                (2000, "£20"),
                (1000, "£10"),
                (500, "£5"),
                (200, "£2"),
                (100, "£1"),
                (50, "50p"),
                (20, "20p"),
                (10, "10p"),
                (5, "5p"),
                (2, "2p"),
                (1, "1p")
            };

            int changeInPence = (int)Math.Round(
                (amountGiven - productPrice) * 100,
                MidpointRounding.AwayFromZero);

            var result = new List<string>();

            foreach (var denomination in denominations)
            {
                if (changeInPence >= denomination.Pence)
                {
                    int count = changeInPence / denomination.Pence;

                    changeInPence %= denomination.Pence;

                    result.Add($"{count} x {denomination.Name}");
                }
            }

            return result;
        }
    }
}
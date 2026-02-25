using System;
using System.Threading.Tasks;

namespace GestionPesajeQ.Services
{
    public class MockScaleService : IScaleService
    {
        private readonly Random _random = new Random();

        public bool IsConnected => true;
        public string PortName { get; set; } = "COM1 (MOCK)";

        public async Task<decimal> GetCurrentWeightAsync()
        {
            // Simulate reading delay
            await Task.Delay(500);

            // Return a random weight between 10.0 and 500.0 kg
            return Math.Round((decimal)(_random.NextDouble() * 490 + 10), 2);
        }
    }
}

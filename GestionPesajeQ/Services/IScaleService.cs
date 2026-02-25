using System.Threading.Tasks;

namespace GestionPesajeQ.Services
{
    public interface IScaleService
    {
        Task<decimal> GetCurrentWeightAsync();
        bool IsConnected { get; }
        string PortName { get; set; }
    }
}

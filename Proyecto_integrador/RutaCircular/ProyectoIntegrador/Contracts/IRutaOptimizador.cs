using RutaCircular.Tools;

namespace RutaCircular.Contracts
{
   
    public interface IRutaOptimizador
    {
        ResultadoRuta CalcularRutaMasCorta(string origen, string destino);
    }
}

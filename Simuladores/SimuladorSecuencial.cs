using SimuladorEntregas.Modelo;

namespace SimuladorEntregas.Simuladores;

public static class SimuladorSecuencial
{
    public static Resultado Ejecutar(int[][] condiciones)
    {
        ArgumentNullException.ThrowIfNull(condiciones);

        var resultado = Resultado.Vacio();

        for (int i = 0; i < condiciones.Length; i++)
        {
            int totalSegundos = Escenarios.CalcularTotalEntrega(condiciones[i]);
            resultado.Registrar(totalSegundos);
        }

        return resultado;
    }
}
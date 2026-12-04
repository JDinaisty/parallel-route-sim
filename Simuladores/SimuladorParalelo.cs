using SimuladorEntregas.Modelo;

namespace SimuladorEntregas.Simuladores;

public static class SimuladorParalelo
{
    public static Resultado Ejecutar(int[][] condiciones)
    {
        ArgumentNullException.ThrowIfNull(condiciones);

        var global = Resultado.Vacio();
        var candado = new object();

        Parallel.For<Resultado>(
            0,
            condiciones.Length,


            () => Resultado.Vacio(),

            (i, estado, local) =>
            {
                int totalSegundos = Escenarios.CalcularTotalEntrega(condiciones[i]);
                local.Registrar(totalSegundos);
                return local;
            },

            local =>
            {
                lock (candado)
                {
                    global.Agregar(local);
                }
            });

        return global;
    }
}
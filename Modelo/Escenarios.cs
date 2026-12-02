namespace SimuladorEntregas.Modelo;

public static class Escenarios
{
    public const int CantidadTramos = 3;

    public static readonly int[] TiemposBaseSegundos = { 8 * 60, 12 * 60, 5 * 60 };

    public static int[][] GenerarNumeros(int cantidad, int semilla)
        => throw new NotImplementedException("TODO (A): Escenarios.GenerarNumeros");

    public static int CalcularTiempoTramo(int tiempoBaseSegundos, int condicion)
        => throw new NotImplementedException("TODO (A): Escenarios.CalcularTiempoTramo");

    public static int CalcularTotalEntrega(int[] condiciones)
        => throw new NotImplementedException("TODO (A): Escenarios.CalcularTotalEntrega");
}

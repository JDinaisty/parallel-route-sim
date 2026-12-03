namespace SimuladorEntregas.Modelo;

public static class Escenarios
{
    public const int CantidadTramos = 3;

    public static readonly int[] TiemposBaseSegundos = { 8 * 60, 12 * 60, 5 * 60 };

    public static int[][] GenerarNumeros(int cantidad, int semilla)
    {
        if (cantidad < 0)
            throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad no puede ser negativa.");

        var random = new Random(semilla);
        var escenarios = new int[cantidad][];

        for (int i = 0; i < cantidad; i++)
        {
            var tramos = new int[CantidadTramos];
            for (int j = 0; j < CantidadTramos; j++)
            {
                tramos[j] = random.Next(0, 100);
            }
            escenarios[i] = tramos;
        }

        return escenarios;
    }

    public static int CalcularTiempoTramo(int tiempoBaseSegundos, int condicion)
    {
        if (condicion < 0 || condicion > 99)
            throw new ArgumentOutOfRangeException(nameof(condicion), "La condición debe estar entre 0 y 99.");

        if (condicion <= 59)
            return tiempoBaseSegundos;

        if (condicion <= 89)
            return tiempoBaseSegundos + (tiempoBaseSegundos / 2);

        return tiempoBaseSegundos * 2;
    }

    public static int CalcularTotalEntrega(int[] condiciones)
    {
        ArgumentNullException.ThrowIfNull(condiciones);

        if (condiciones.Length != CantidadTramos)
            throw new ArgumentException($"Se esperaban {CantidadTramos} tramos.", nameof(condiciones));

        int totalSegundos = 0;
        for (int i = 0; i < CantidadTramos; i++)
        {
            totalSegundos += CalcularTiempoTramo(TiemposBaseSegundos[i], condiciones[i]);
        }

        return totalSegundos;
    }
}
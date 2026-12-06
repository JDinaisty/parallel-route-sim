using System.Diagnostics;

namespace SimuladorEntregas.Pruebas;

public static class Medidor
{
    public static double[] MedirTiempos(Action accion, int repeticiones = 5)
    {
        ArgumentNullException.ThrowIfNull(accion);

        if (repeticiones <= 0)
            throw new ArgumentOutOfRangeException(nameof(repeticiones), "Debe haber al menos una repetición.");

        accion();

        var tiemposMs = new double[repeticiones];
        var sw = new Stopwatch();

        for (int i = 0; i < repeticiones; i++)
        {
            sw.Restart();
            accion();
            sw.Stop();
            tiemposMs[i] = sw.Elapsed.TotalMilliseconds;
        }

        return tiemposMs;
    }

    public static double Mediana(IReadOnlyList<double> tiempos)
    {
        ArgumentNullException.ThrowIfNull(tiempos);

        if (tiempos.Count == 0)
            throw new ArgumentException("Debe haber al menos un tiempo.", nameof(tiempos));

        var ordenados = tiempos.ToArray();
        Array.Sort(ordenados);

        int mitad = ordenados.Length / 2;
        if (ordenados.Length % 2 == 1)
            return ordenados[mitad];

        return (ordenados[mitad - 1] + ordenados[mitad]) / 2.0;
    }

    public static double MedirMediana(Action accion, int repeticiones = 5)
        => Mediana(MedirTiempos(accion, repeticiones));

    public static double Speedup(double tiempoSecuencialMs, double tiempoParaleloMs)
    {
        if (tiempoParaleloMs <= 0)
            throw new ArgumentOutOfRangeException(nameof(tiempoParaleloMs), "El tiempo paralelo debe ser mayor que cero.");

        return tiempoSecuencialMs / tiempoParaleloMs;
    }
}


using System.Diagnostics;

namespace SimuladorEntregas.Pruebas;

public sealed class ResultadoMedicion
{
    public double[] TiemposMs { get; }
    public double MedianaMs { get; }

    public ResultadoMedicion(double[] tiemposMs, double medianaMs)
    {
        TiemposMs = tiemposMs;
        MedianaMs = medianaMs;
    }
}

public static class Medidor
{
    public static ResultadoMedicion Medir(
        Action accion,
        int repeticiones = 5)
    {
        ArgumentNullException.ThrowIfNull(accion);

        if (repeticiones < 5)
            throw new ArgumentOutOfRangeException(
                nameof(repeticiones),
                "Se requieren al menos cinco mediciones.");

        // Calentamiento: no se incluye en los tiempos registrados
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

        // Se ordenan las mediciones para obtener la mediana
        Array.Sort(tiemposMs);

        int mitad = repeticiones / 2;

        double mediana = repeticiones % 2 == 1
            ? tiemposMs[mitad]
            : (tiemposMs[mitad - 1] + tiemposMs[mitad]) / 2.0;

        return new ResultadoMedicion(tiemposMs, mediana);
    }

    public static double Speedup(
        double tiempoSecuencialMs,
        double tiempoParaleloMs)
    {
        if (tiempoSecuencialMs < 0)
            throw new ArgumentOutOfRangeException(
                nameof(tiempoSecuencialMs));

        if (tiempoParaleloMs <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(tiempoParaleloMs),
                "El tiempo paralelo debe ser mayor que cero.");

        return tiempoSecuencialMs / tiempoParaleloMs;
    }

    public static double Eficiencia(
        double speedup,
        int nucleos)
    {
        if (speedup < 0)
            throw new ArgumentOutOfRangeException(
                nameof(speedup),
                "El speedup no puede ser negativo.");

        if (nucleos <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(nucleos),
                "La cantidad de núcleos debe ser mayor que cero.");

        return speedup / nucleos;
    }
}

using System.Diagnostics;

namespace SimuladorEntregas.Pruebas;

public static class Medidor
{
    public static double MedirMediana(Action accion, int repeticiones = 5)
    {
        ArgumentNullException.ThrowIfNull(accion);

        if (repeticiones <= 0)
            throw new ArgumentOutOfRangeException(nameof(repeticiones), "Debe haber al menos una repetición.");

        // Ejecución de calentamiento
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

        Array.Sort(tiemposMs);

        int mitad = repeticiones / 2;
        if (repeticiones % 2 == 1)
            return tiemposMs[mitad];

        return (tiemposMs[mitad - 1] + tiemposMs[mitad]) / 2.0;
    }

    public static double Speedup(double tiempoSecuencialMs, double tiempoParaleloMs)
    {
        if (tiempoParaleloMs <= 0)
            throw new ArgumentOutOfRangeException(nameof(tiempoParaleloMs), "El tiempo paralelo debe ser mayor que cero.");

        return tiempoSecuencialMs / tiempoParaleloMs;
    }
}
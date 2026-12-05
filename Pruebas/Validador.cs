using SimuladorEntregas.Modelo;

namespace SimuladorEntregas.Pruebas;

public static class Validador
{
    public static bool Comparar(Resultado secuencial, Resultado paralelo, out string mensaje)
    {
        ArgumentNullException.ThrowIfNull(secuencial);
        ArgumentNullException.ThrowIfNull(paralelo);

        var diferencias = new List<string>();

       
        if (secuencial.CantidadEntregas != paralelo.CantidadEntregas)
            diferencias.Add($"cantidad ({secuencial.CantidadEntregas} contra {paralelo.CantidadEntregas})");

        if (secuencial.SumaSegundos != paralelo.SumaSegundos)
            diferencias.Add($"suma de segundos ({secuencial.SumaSegundos} contra {paralelo.SumaSegundos})");

        if (secuencial.MinimoSegundos != paralelo.MinimoSegundos)
            diferencias.Add($"mínimo ({secuencial.MinimoSegundos} contra {paralelo.MinimoSegundos})");

        if (secuencial.MaximoSegundos != paralelo.MaximoSegundos)
            diferencias.Add($"máximo ({secuencial.MaximoSegundos} contra {paralelo.MaximoSegundos})");

        if (secuencial.EntregasHasta30 != paralelo.EntregasHasta30)
            diferencias.Add($"entregas hasta 30 min ({secuencial.EntregasHasta30} contra {paralelo.EntregasHasta30})");

        if (secuencial.EntregasMasDe45 != paralelo.EntregasMasDe45)
            diferencias.Add($"entregas de más de 45 min ({secuencial.EntregasMasDe45} contra {paralelo.EntregasMasDe45})");



        if (Math.Round(secuencial.PromedioMinutos, 2) != Math.Round(paralelo.PromedioMinutos, 2))
            diferencias.Add("promedio");

        if (Math.Round(secuencial.PorcentajeHasta30, 2) != Math.Round(paralelo.PorcentajeHasta30, 2))
            diferencias.Add("porcentaje hasta 30 min");

        if (Math.Round(secuencial.PorcentajeMasDe45, 2) != Math.Round(paralelo.PorcentajeMasDe45, 2))
            diferencias.Add("porcentaje de más de 45 min");

        mensaje = diferencias.Count == 0
            ? "Coinciden: cantidad, suma, mínimo, máximo, hasta 30 min y más de 45 min"
            : "Diferencias en: " + string.Join("; ", diferencias);

        return diferencias.Count == 0;
    }
}
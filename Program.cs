using SimuladorEntregas.Modelo;
using SimuladorEntregas.Pruebas;
using SimuladorEntregas.Simuladores;

int[] tamanos = { 10_000, 100_000, 1_000_000 };
const int semilla = 42;
int nucleos = Environment.ProcessorCount;

Console.WriteLine("SIMULADOR DE TIEMPOS DE ENTREGA");
Console.WriteLine($"Núcleos lógicos disponibles: {nucleos}");
Console.WriteLine(new string('=', 65));

foreach (int cantidad in tamanos)
{
    Console.WriteLine($"SIMULACIONES: {cantidad:N0}");
    Console.WriteLine(new string('-', 65));

    // Los escenarios se generan antes de iniciar las mediciones.
    int[][] escenarios = Escenarios.GenerarNumeros(cantidad, semilla);

    // Medición de la versión secuencial.
    Resultado? resultadoSecuencial = null;

    ResultadoMedicion medicionSecuencial = Medidor.Medir(() =>
    {
        resultadoSecuencial = SimuladorSecuencial.Ejecutar(escenarios);
    });

    // Medición de la versión paralela.
    Resultado? resultadoParalelo = null;

    ResultadoMedicion medicionParalela = Medidor.Medir(() =>
    {
        resultadoParalelo = SimuladorParalelo.Ejecutar(escenarios);
    });

    // Resultados de ambas versiones
    MostrarResultados("VERSIÓN SECUENCIAL", resultadoSecuencial!);
    MostrarMediciones("Mediciones secuenciales", medicionSecuencial);

    MostrarResultados("VERSIÓN PARALELA", resultadoParalelo!);
    MostrarMediciones("Mediciones paralelas", medicionParalela);

    // Validación
    bool coinciden = Validador.Comparar(
        resultadoSecuencial!,
        resultadoParalelo!,
        out string mensaje);

    Console.WriteLine("VALIDACIÓN");
    Console.WriteLine(mensaje);
    Console.WriteLine($"Resultado: {(coinciden ? "CORRECTO" : "ERROR")}");

    // Comparación de rendimiento
    double speedup = Medidor.Speedup(
        medicionSecuencial.MedianaMs,
        medicionParalela.MedianaMs);

    double eficiencia = Medidor.Eficiencia(speedup, nucleos);

    Console.WriteLine();
    Console.WriteLine("COMPARACIÓN DE RENDIMIENTO");
    Console.WriteLine($"Mediana secuencial: {medicionSecuencial.MedianaMs:F4} ms");
    Console.WriteLine($"Mediana paralela:   {medicionParalela.MedianaMs:F4} ms");
    Console.WriteLine($"Speedup: {speedup:F2} veces");
    Console.WriteLine($"Eficiencia: {eficiencia:F4} ({eficiencia * 100:F2}%)");

    if (speedup > 1)
        Console.WriteLine("La versión paralela fue más rápida.");
    else if (speedup < 1)
        Console.WriteLine("La versión secuencial fue más rápida.");
    else
        Console.WriteLine("Ambas versiones tuvieron el mismo rendimiento.");

    Console.WriteLine();
    Console.WriteLine(new string('=', 65));
    Console.WriteLine();
}

static void MostrarResultados(string titulo, Resultado resultado)
{
    Console.WriteLine();
    Console.WriteLine(titulo);

    Console.WriteLine($"Cantidad de entregas: {resultado.CantidadEntregas:N0}");
    Console.WriteLine($"Suma total de segundos: {resultado.SumaSegundos:N0}");
    Console.WriteLine($"Tiempo mínimo: {resultado.MinimoSegundos / 60.0:F2} minutos");
    Console.WriteLine($"Tiempo máximo: {resultado.MaximoSegundos / 60.0:F2} minutos");
    Console.WriteLine($"Tiempo promedio: {resultado.PromedioMinutos:F2} minutos");

    Console.WriteLine(
        $"Entregas hasta 30 minutos: {resultado.EntregasHasta30:N0} " +
        $"({resultado.PorcentajeHasta30:F2}%)");

    Console.WriteLine(
        $"Entregas de más de 45 minutos: {resultado.EntregasMasDe45:N0} " +
        $"({resultado.PorcentajeMasDe45:F2}%)");
}

static void MostrarMediciones(string titulo, ResultadoMedicion medicion)
{
    Console.WriteLine();
    Console.WriteLine(titulo);

    for (int i = 0; i < medicion.TiemposMs.Length; i++)
    {
        Console.WriteLine(
            $"Ejecución {i + 1}: {medicion.TiemposMs[i]:F4} ms");
    }

    Console.WriteLine($"Mediana: {medicion.MedianaMs:F4} ms");
}
using SimuladorEntregas.Modelo;
using SimuladorEntregas.Pruebas;
using SimuladorEntregas.Simuladores;

int[] tamanos = { 10_000, 100_000, 1_000_000 };
const int semilla = 42;

Console.WriteLine($"Núcleos lógicos disponibles: {Environment.ProcessorCount}");
Console.WriteLine(new string('-', 60));

foreach (int cantidad in tamanos)
{

    int[][] escenarios = Escenarios.GenerarNumeros(cantidad, semilla);
    Resultado? resultadoSecuencial = null;

    double medianaMs = Medidor.MedirMediana(() =>
    {
        resultadoSecuencial = SimuladorSecuencial.Ejecutar(escenarios);
    });

    Console.WriteLine($"Simulaciones: {cantidad:N0}");
    Console.WriteLine("Versión secuencial");
    Console.WriteLine($"Tiempo promedio de entrega: {resultadoSecuencial!.PromedioMinutos:F2} minutos");
    Console.WriteLine($"Tiempo mínimo / máximo: {resultadoSecuencial.MinimoSegundos / 60.0:F2} / {resultadoSecuencial.MaximoSegundos / 60.0:F2} minutos");
    Console.WriteLine($"Entregas hasta 30 minutos: {resultadoSecuencial.EntregasHasta30:N0} ({resultadoSecuencial.PorcentajeHasta30:F2}%)");
    Console.WriteLine($"Entregas de más de 45 minutos: {resultadoSecuencial.EntregasMasDe45:N0} ({resultadoSecuencial.PorcentajeMasDe45:F2}%)");
    Console.WriteLine($"Mediana tiempo secuencial: {medianaMs:F4} ms");
    Console.WriteLine();

    Resultado? resultadoParalelo = null;

    double medianaParaleloMs = Medidor.MedirMediana(() =>
    {
        resultadoParalelo = SimuladorParalelo.Ejecutar(escenarios);
    });

    Console.WriteLine("Versión paralela");
    Console.WriteLine($"Tiempo promedio de entrega: {resultadoParalelo!.PromedioMinutos:F2} minutos");
    Console.WriteLine($"Tiempo mínimo / máximo: {resultadoParalelo.MinimoSegundos / 60.0:F2} / {resultadoParalelo.MaximoSegundos / 60.0:F2} minutos");
    Console.WriteLine($"Entregas hasta 30 minutos: {resultadoParalelo.EntregasHasta30:N0} ({resultadoParalelo.PorcentajeHasta30:F2}%)");
    Console.WriteLine($"Entregas de más de 45 minutos: {resultadoParalelo.EntregasMasDe45:N0} ({resultadoParalelo.PorcentajeMasDe45:F2}%)");
    Console.WriteLine($"Mediana tiempo paralelo: {medianaParaleloMs:F4} ms");
    


    bool coinciden = Validador.Comparar(resultadoSecuencial, resultadoParalelo, out string mensaje);
    double speedup = Medidor.Speedup(medianaMs, medianaParaleloMs);

    Console.WriteLine();
    Console.WriteLine($"Validación secuencial vs paralelo: {(coinciden ? "Coinciden" : "NO coinciden (" + mensaje + ")")}");
    Console.WriteLine($"Speedup: {speedup:F2} veces");
    Console.WriteLine(new string('-', 60));
    Console.WriteLine();
}
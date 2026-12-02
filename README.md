# Simulador de tiempos de entrega

Proyecto final de programación paralela. Simula muchas entregas de un mismo recorrido
(3 tramos) con una versión secuencial y otra paralela (`Parallel.For`) y las compara.

## Cómo ejecutarlo

Requisito: .NET 9 SDK.

```
dotnet run -c Release
```

Se debe ejecutar en modo Release para que los tiempos sean representativos.

## Estructura

| Archivo | Responsable | Qué contiene |
|---|---|---|
| `Program.cs` | C | Flujo principal: corre las pruebas y muestra los resultados |
| `Modelo/Resultado.cs` | B | Los 6 totales, cómo combinarlos, promedio y porcentajes |
| `Modelo/Escenarios.cs` | A | Números aleatorios y reglas de los tramos (en segundos enteros) |
| `Simuladores/SimuladorSecuencial.cs` | A | Versión secuencial |
| `Simuladores/SimuladorParalelo.cs` | B | Versión paralela con acumuladores locales |
| `Pruebas/Validador.cs` | C | Compara secuencial contra paralela |
| `Pruebas/Medidor.cs` | C | Stopwatch, mediana y speedup |

## Reglas de trabajo

- Cada quien edita solo sus archivos, en su propia rama (`a-modelo`, `b-paralela`, `c-medicion`).
- Un commit por cada cambio, y cada commit debe compilar.
- Las firmas de los métodos no se cambian sin avisar al grupo.

## Equipo de pruebas

- Procesador: (completar)
- Núcleos lógicos: (completar)

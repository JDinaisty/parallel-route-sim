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

- Procesador: Intel Core i5-8265U (1.60 GHz)
- Núcleos físicos: 4
- Núcleos lógicos: 8
- Memoria RAM: 16 GB
- Sistema operativo: Windows 11 Pro (10.0.26300)
- .NET: 9.0

## Medición

- Una corrida de calentamiento por versión y tamaño.
- Cinco corridas cronometradas por versión y tamaño.
- Se reporta la mediana y el speedup (tiempo secuencial / tiempo paralelo).
- Solo se mide el procesamiento: la generación de escenarios y la impresión quedan fuera.

## Video de respaldo

- Pendiente.

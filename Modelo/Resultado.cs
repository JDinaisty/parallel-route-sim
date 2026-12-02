namespace SimuladorEntregas.Modelo;

public sealed class Resultado
{
    public static Resultado Vacio()
        => throw new NotImplementedException("TODO (B): Resultado.Vacio");

    public void Registrar(int totalSegundos)
        => throw new NotImplementedException("TODO (B): Resultado.Registrar");

    public void Agregar(Resultado otro)
        => throw new NotImplementedException("TODO (B): Resultado.Agregar");

    public double PromedioMinutos
        => throw new NotImplementedException("TODO (B): Resultado.PromedioMinutos");

    public double PorcentajeHasta30
        => throw new NotImplementedException("TODO (B): Resultado.PorcentajeHasta30");

    public double PorcentajeMasDe45
        => throw new NotImplementedException("TODO (B): Resultado.PorcentajeMasDe45");
}

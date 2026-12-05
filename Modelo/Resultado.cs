namespace SimuladorEntregas.Modelo;

public sealed class Resultado
{
    private const int Segundos30Minutos = 30 * 60;
    private const int Segundos45Minutos = 45 * 60;

    private int _minimoSegundos = int.MaxValue;
    private int _maximoSegundos = int.MinValue;

    public int CantidadEntregas { get; private set; }
    public long SumaSegundos { get; private set; }
    public int EntregasHasta30 { get; private set; }
    public int EntregasMasDe45 { get; private set; }

    public int MinimoSegundos => CantidadEntregas == 0 ? 0 : _minimoSegundos;
    public int MaximoSegundos => CantidadEntregas == 0 ? 0 : _maximoSegundos;

    public static Resultado Vacio() => new();

    public void Registrar(int totalSegundos)
    {
        CantidadEntregas++;
        SumaSegundos += totalSegundos;

        if (totalSegundos < _minimoSegundos)
            _minimoSegundos = totalSegundos;

        if (totalSegundos > _maximoSegundos)
            _maximoSegundos = totalSegundos;

        if (totalSegundos <= Segundos30Minutos)
            EntregasHasta30++;

        if (totalSegundos > Segundos45Minutos)
            EntregasMasDe45++;
    }

    public void Agregar(Resultado otro)
    {
        ArgumentNullException.ThrowIfNull(otro);

        if (otro.CantidadEntregas == 0)
            return;

        CantidadEntregas += otro.CantidadEntregas;
        SumaSegundos += otro.SumaSegundos;
        EntregasHasta30 += otro.EntregasHasta30;
        EntregasMasDe45 += otro.EntregasMasDe45;

        if (otro._minimoSegundos < _minimoSegundos)
            _minimoSegundos = otro._minimoSegundos;

        if (otro._maximoSegundos > _maximoSegundos)
            _maximoSegundos = otro._maximoSegundos;
    }

    public double PromedioMinutos
        => CantidadEntregas == 0 ? 0.0 : (SumaSegundos / 60.0) / CantidadEntregas;

    public double PorcentajeHasta30
        => CantidadEntregas == 0 ? 0.0 : (EntregasHasta30 * 100.0) / CantidadEntregas;

    public double PorcentajeMasDe45
        => CantidadEntregas == 0 ? 0.0 : (EntregasMasDe45 * 100.0) / CantidadEntregas;
}
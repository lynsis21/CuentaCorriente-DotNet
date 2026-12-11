using System;

namespace CuentaCorriente.Datos
{
    /// <summary>Una cuenta tal como viene de la base de datos.</summary>
    public class CuentaInfo
    {
        public int IdCuenta { get; set; }
        public string Numero { get; set; }
        public string Titular { get; set; }
        public string Moneda { get; set; }
        public decimal Saldo { get; set; }
        public bool Activa { get; set; }
    }

    /// <summary>Un movimiento de una cuenta.</summary>
    public class MovimientoInfo
    {
        public long IdTransaccion { get; set; }
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; }
        public string Causa { get; set; }
        public decimal Monto { get; set; }
        public decimal SaldoResultante { get; set; }
        public string Descripcion { get; set; }
    }

    /// <summary>Elemento de una lista desplegable (moneda, tipo o causa).</summary>
    public class ItemCatalogo
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
}

using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.Http;
using CuentaCorriente.Datos;
using CuentaCorriente.Api.Models;

namespace CuentaCorriente.Api.Controllers
{
    /// <summary>
    /// API REST de cuentas. Cada metodo devuelve un codigo HTTP que dice que paso:
    /// 200 OK, 201 Created, 400 Bad Request, 404 Not Found.
    /// </summary>
    [RoutePrefix("api/cuentas")]
    public class CuentasController : ApiController
    {
        private readonly RepositorioCuentas _repo = new RepositorioCuentas();

        // GET api/cuentas
        [HttpGet, Route("")]
        public IHttpActionResult Listar()
        {
            List<CuentaInfo> cuentas = _repo.ListarCuentas();
            return Ok(cuentas);
        }

        // GET api/cuentas/5  -> 200 o 404
        [HttpGet, Route("{id:int}")]
        public IHttpActionResult Obtener(int id)
        {
            CuentaInfo cuenta = _repo.ObtenerCuenta(id);
            if (cuenta == null)
                return NotFound();

            return Ok(cuenta);
        }

        // POST api/cuentas  -> 201 o 400
        [HttpPost, Route("")]
        public IHttpActionResult Crear([FromBody] NuevaCuentaRequest pedido)
        {
            if (pedido == null || !ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                int id = _repo.CrearCuenta(pedido.Numero, pedido.Titular, pedido.Moneda, pedido.SaldoInicial);
                CuentaInfo creada = _repo.ObtenerCuenta(id);

                // 201 Created + cabecera Location con la direccion del recurso nuevo
                return Created("api/cuentas/" + id, creada);
            }
            catch (SqlException ex) when (ex.Number >= 50000)
            {
                // Errores de negocio que lanza el stored procedure (THROW 5xxxx)
                return BadRequest(ex.Message);
            }
        }

        // POST api/cuentas/5/movimientos  -> 201 o 400 o 404
        [HttpPost, Route("{id:int}/movimientos")]
        public IHttpActionResult RegistrarMovimiento(int id, [FromBody] NuevoMovimientoRequest pedido)
        {
            if (pedido == null || !ModelState.IsValid)
                return BadRequest(ModelState);

            if (_repo.ObtenerCuenta(id) == null)
                return NotFound();

            int tipo = pedido.Tipo.ToLowerInvariant() == "retiro"
                ? RepositorioCuentas.TipoRetiro
                : RepositorioCuentas.TipoDeposito;

            try
            {
                decimal saldo = _repo.RegistrarMovimiento(id, tipo, pedido.IdCausa, pedido.Monto, pedido.Descripcion);
                return Created("api/cuentas/" + id, new { idCuenta = id, saldoResultante = saldo });
            }
            catch (SqlException ex) when (ex.Number >= 50000)
            {
                return BadRequest(ex.Message);   // por ejemplo: "Saldo insuficiente."
            }
        }

        // PUT api/cuentas/5  -> 200 o 404   (reemplaza el titular)
        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Actualizar(int id, [FromBody] ActualizarCuentaRequest pedido)
        {
            if (pedido == null || !ModelState.IsValid)
                return BadRequest(ModelState);

            if (!_repo.ActualizarTitular(id, pedido.Titular))
                return NotFound();

            return Ok(_repo.ObtenerCuenta(id));
        }

        // DELETE api/cuentas/5  -> 204 o 404   (solo desactiva, no borra)
        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Desactivar(int id)
        {
            if (!_repo.DesactivarCuenta(id))
                return NotFound();

            return StatusCode(System.Net.HttpStatusCode.NoContent);
        }
    }
}

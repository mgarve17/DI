using System;
using System.Collections.Generic;
using System.Text;

namespace CalculadoraDocumentacion
{
    /// <summary>
    /// Calcula el importe de entradas a partir de un precio unitario
    /// y permite aplicar descuentos porcentuales.
    /// </summary>

    public class CalculadoraEntradas
    {

        /// <summary>
        /// Obtiene el precio unitario de la entrada antes de aplicar descuentos.
        /// </summary>
        /// <value>El precio unitario de la entrada en euros.</value>
        public decimal PrecioUnitario { get; }

        /// <summary>
        /// crea una calculadora con el precio indicado por entrada.
        /// </summary>
        /// <param name="precioUnitario"></param>
        /// precio de cada entrada en euros. Debe ser mayor o igual a cero.
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        /// se lanza si el precio unitario es menor que cero.
        public CalculadoraEntradas(decimal precioUnitario)
        {
            if (precioUnitario < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(precioUnitario));

            PrecioUnitario = precioUnitario;
        }

        /// <summary>
        /// Calcula el subtotal de la compra de entradas sin aplicar descuentos.
        /// </summary>
        /// <param name="cantidad">
        /// La cantidad de entradas a comprar.
        /// </param>
        /// <returns>
        /// El subtotal de la compra en euros sin descuentos.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Se lanza si la cantidad es menor o igual a cero.
        /// </exception>
        public decimal CalcularSubtotal(int cantidad)
        {
            if (cantidad <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(cantidad));

            return PrecioUnitario * cantidad;
        }

        /// <summary>
        /// Calcula el precio final de la compra de entradas aplicando un descuento porcentual.
        /// </summary>
        /// <param name="cantidad">
        /// La cantidad de entradas a comprar.
        /// </param>
        /// <param name="descuentoPorcentaje">
        /// El porcentaje de descuento a aplicar.
        /// </param>
        /// <returns>
        /// El precio final de la compra en euros.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Se lanza si el porcentaje de descuento es menor que cero o mayor que 100.
        /// </exception>
        /// <remarks>
        /// El descuento del 0% significa que no hay descuento, mientras que el 100% significa que la entrada es gratuita.
        /// </remarks>
        public decimal CalcularPrecioFinal(
            int cantidad, decimal descuentoPorcentaje)
        {
            if (descuentoPorcentaje < 0 ||
                descuentoPorcentaje > 100)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(descuentoPorcentaje));
            }

            decimal subtotal = CalcularSubtotal(cantidad);

            return subtotal * (1 - descuentoPorcentaje / 100m);
        }
    }
}

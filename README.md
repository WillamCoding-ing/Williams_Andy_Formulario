# Pizzería La Toscana

> La aplicación es un formulario de la Pizzería La Toscana, que permite obtener los datos del cliente y también la pizza que el cliente desea, incluyendo la cantidad, el tamaño, los ingredientes extras y incluso el tipo de entrega que se desea.   

---

## Datos del Autor
- **Nombre:** Andy Williams Rijo Báez
- **Matrícula:** 2025-0114

---

## Datos de Entrada
- **Nombre completo (`string`):** Nombre del cliente ingresado en `txtNombre`.
- **Teléfono (`string`):** Número de contacto del cliente ingresado en `txtTelefono`.
- **Cantidad (`int`):** Número de pizzas seleccionadas mediante `nudCantidad` (`NumericUpDown` con rango de `1` a `20`).
- **Tamaño (`RadioButton`):** Selección única dentro de `grpTamano` entre **Personal** (`RD$ 250`), **Mediana** (`RD$ 450`) o **Familiar** (`RD$ 700`).
- **Ingredientes extra (`CheckBox`):** Selección múltiple dentro de `grpExtras` entre **Queso extra** (`RD$ 80`), **Pepperoni** (`RD$ 100`) y **Vegetales** (`RD$ 60`) por pizza.
- **Tipo de entrega (`RadioButton`):** Selección única dentro de `grpEntrega` entre **Para llevar** (5% de descuento), **A domicilio** (recargo fijo de `RD$ 150`) o **En el local** (sin cargo ni descuento).

---

## Datos que Procesa
- **Valida los datos obligatorios:** Al presionar `btnCalcular`, verifica mediante `MessageBox` que el nombre y el teléfono no estén vacíos, y que se haya seleccionado un tamaño y un tipo de entrega.
- **Controla estados de interfaz:** Mantiene `grpExtras` deshabilitado hasta que se elija un tamaño y mantiene `pnlResumen` oculto hasta realizar un cálculo válido.
- **Calcula el subtotal:** Suma el precio del tamaño elegido más los ingredientes extra seleccionados y multiplica el resultado por la cantidad de pizzas: `(tamaño + ingredientes extra) × cantidad`.
- **Calcula descuentos y recargos:** Aplica un `5%` de descuento sobre el subtotal si es **Para llevar**, o suma `RD$ 150.00` de recargo si es **A domicilio**.
- **Calcula el total final:** Obtiene el monto a pagar mediante la fórmula `subtotal - descuento + recargo`.

---

## Datos de Salida
- **Panel de resumen (`pnlResumen`):** Se hace visible tras validar y calcular el pedido, mostrando en etiquetas (`lblSubtotal`, `lblDescuento`, `lblRecargo`, `lblTotal`) todos los montos formateados en `RD$` con dos decimales.

---

## Capturas de Pantalla

### Caso #1: Formulario en estado inicial
<img width="795" height="608" alt="FormInicial1" src="https://github.com/user-attachments/assets/066a50ed-3643-46bb-9b44-9bfcf22f4a86" />


### Caso #2: Cálculo de pedido realizado
<img width="802" height="615" alt="FormCalrealizado1" src="https://github.com/user-attachments/assets/340c3f54-a9e4-4e42-8481-ffda2c674d36" />


### Caso #3: Mensaje de validación
<img width="798" height="616" alt="FormVal1" src="https://github.com/user-attachments/assets/601af687-fa90-41b6-944b-2654d36aadbf" />

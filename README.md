# Cajero Correcaminos – Evaluación final de Estructuras de Datos (CIIN1190P)

Prototipo en C# (.NET 8, Windows Forms) del rediseño transaccional de una billetera móvil.

## Cómo ejecutar
1. Abrir `CajeroCorrecaminos.sln` en Visual Studio 2022 o posterior (carga de trabajo "Desarrollo de escritorio .NET").
2. Ejecutar (F5). Cuentas de prueba: 1001/1234, 1002/1111, 1003/2222.
3. Botón **⚙ Panel técnico** (o Ctrl + Shift + L) → menú con una tarjeta por formulario independiente.

## Estructuras (carpeta Estructuras)
| Estructura | Archivo | Uso |
|---|---|---|
| Cola FIFO | Cola.cs | Llegada de transacciones y reintentos |
| Pila LIFO | Pila.cs | Revertir el último abono |
| Lista doble | ListaEnlazada.cs | Historial de operaciones |
| Lista circular | ListaCircular.cs | Turnos del temporizador de reintentos |
| Árbol BST | ArbolBST.cs | Índice de operaciones por código |
| Grafo + Dijkstra | Grafo.cs | Rutas de sincronización entre agencias |

## Panel técnico (carpeta `Forms Panel Técnico`, un formulario por tema)
| Formulario | Muestra |
|---|---|
| FormLaboratorio | Menú con una tarjeta por opción |
| FormLabCola | Cola de llegadas, reintentos y turnos circulares |
| FormLabPila | Pila de reversas (LIFO) por cuenta |
| FormLabArbol | Búsqueda por código: árbol BST vs lista |
| FormLabGrafo | Red de agencias y ruta mínima (Dijkstra) |
| FormLabRendimiento | Arreglo estático vs estructuras dinámicas |
| FormLabPruebas | 30 casos de prueba con registro fechado |
| FormLabCajero | Fila de clientes y efectivo del dispensador |

## Servicios
Banco (lógica), ProcesadorCola (cola + reintentos), GeneradorCarga (picos con semilla 2026), Medicion (estática vs dinámica), CasosDePrueba (30 casos).

## Evidencias a generar (con fecha)
- Panel técnico → **Casos de prueba** → Ejecutar → Guardar registro (.txt en Documentos) + captura.
- Panel técnico → **Rendimiento** → captura (los conteos son deterministas).
- Capturas de cola, árbol y grafo.

# Máquina de Café - Práctica TDD

## Información General

**Asignatura:** Ingeniería de Software
**Tema:** Test-Driven Development (TDD)
**Proyecto:** Máquina de Café
**Tecnología:** C# .NET 8 + NUnit

---

## Objetivo

Implementar una Máquina de Café aplicando la metodología **Test-Driven Development (TDD)**, siguiendo el ciclo:

1. **RED** – Escribir una prueba que falle.
2. **GREEN** – Escribir el código mínimo para que la prueba pase.
3. **REFACTOR** – Mejorar el diseño del código sin romper las pruebas.

---

## ¿Qué es TDD?

Test-Driven Development (TDD) es una metodología de desarrollo de software en la que primero se crean las pruebas automatizadas y luego se desarrolla el código necesario para satisfacerlas.

### Beneficios de TDD

* Mayor calidad del software.
* Detección temprana de errores.
* Código más limpio y mantenible.
* Facilidad para realizar refactorizaciones.
* Mayor cobertura de pruebas.

---

## Estructura del Proyecto

```text
MaquinaCafeTDD
│
├── MaquinaCafe
│   ├── CafeMachine.cs
│   └── Program.cs
│
└── MaquinaCafe.Tests
    └── CafeMachineTests.cs


## Casos de Prueba Implementados

| Código | Descripción                                      |
| ------ | ------------------------------------------------ |
| TC-01  | Insertar monedas acumula el saldo                |
| TC-02  | Seleccionar bebida con saldo suficiente          |
| TC-03  | Seleccionar bebida con saldo insuficiente        |
| TC-04  | Obtener cambio correcto                          |
| TC-05  | Lanzar excepción para bebida inexistente         |
| TC-06  | Obtener menú de bebidas                          |
| TC-07  | Devolver monedas reinicia el saldo               |
| TC-08  | No dispensar bebida cuando el stock está agotado |

---

## Aplicación del Ciclo TDD

### Fase RED

Se escribieron los ocho casos de prueba antes de implementar la lógica de negocio. Inicialmente todas las pruebas fallaban porque la clase de producción aún no existía.

### Fase GREEN

Se implementó el código mínimo necesario para satisfacer cada prueba y lograr que todas pasaran correctamente.

### Fase REFACTOR

Se mejoró la organización del código, se eliminaron posibles duplicaciones y se mantuvo la funcionalidad validando que todas las pruebas continuaran pasando.

---

## Funcionalidades Implementadas

* Insertar monedas.
* Consultar saldo.
* Seleccionar bebidas.
* Validar saldo suficiente.
* Obtener cambio.
* Devolver monedas.
* Consultar menú de bebidas.
* Control de stock.
* Manejo de excepciones para bebidas inexistentes.

---

## Cómo Ejecutar el Proyecto

### Requisitos

* Visual Studio 2022 o superior.
* .NET 8 SDK.

### Paquetes Utilizados

* NUnit
* NUnit3TestAdapter
* Microsoft.NET.Test.Sdk

### Ejecutar las Pruebas

1. Abrir la solución en Visual Studio.
2. Compilar la solución.
3. Abrir **Test Explorer**.
4. Seleccionar **Run All Tests**.

---

## Resultado Esperado

Las ocho pruebas deben ejecutarse satisfactoriamente y mostrarse en verde dentro de Test Explorer.

```text
8 Tests Passed
0 Failed
0 Skipped
```

---

## Conclusión

Esta práctica permitió aplicar el enfoque TDD mediante la construcción incremental de una Máquina de Café. El uso de pruebas automatizadas desde el inicio facilitó la validación continua del sistema y permitió desarrollar una solución más confiable, mantenible y alineada con las buenas prácticas de ingeniería de software.

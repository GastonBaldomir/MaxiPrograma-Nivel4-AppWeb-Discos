# 🎵 Aplicación de Gestión de Discos – ASP.NET MVC

## 📌 Descripción
Aplicación web desarrollada con **ASP.NET MVC** que permite gestionar un catálogo de discos musicales.  
El sistema permite **registrar, modificar, eliminar y listar discos**, asociándolos a su **género** y **estilo**, utilizando formularios y vistas Razor.

El proyecto fue realizado como práctica del patrón **Modelo–Vista–Controlador (MVC)**, aplicando conceptos de separación de responsabilidades, uso de controladores, vistas y lógica de negocio.

---

## 🧩 Funcionalidades principales
- 📀 Alta de discos
- ✏️ Modificación de discos existentes
- ❌ Baja de discos
- 📋 Listado general de discos
- 🎼 Asociación de discos con **género** y **estilo**
- 🔽 Uso de desplegables cargados dinámicamente
- 🧠 Manejo de datos mediante objetos de dominio

---

## 🏗️ Arquitectura del proyecto
El proyecto está organizado en capas, siguiendo buenas prácticas:

- **Dominio**  
  Clases que representan las entidades del sistema (por ejemplo: `Disco`, `Genero`, `Estilo`).

- **Negocio**  
  Clases que contienen la lógica de la aplicación y el acceso a datos (ABML).

- **Controladores**  
  Encargados de recibir las solicitudes, procesar la información y retornar las vistas correspondientes.

- **Vistas Razor**  
  Interfaces de usuario desarrolladas con Razor, generadas en parte mediante **scaffolding**.

---

## 🔧 Tecnologías utilizadas
- ASP.NET MVC
- C#
- Razor Views
- HTML y CSS
- Scaffolding
- Patrón MVC
- Conceptos de ABML (Alta, Baja, Modificación y Listado)

---

## 🎯 Objetivo del proyecto
El objetivo principal fue **aprender y aplicar el patrón MVC**, comprendiendo el rol de:
- Controladores
- Vistas Razor
- Clases de dominio
- Lógica de negocio
- Uso de formula

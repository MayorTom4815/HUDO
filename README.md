![logo](assets/logo.png)

# 🕹️ HUDO (HUD Overlay)

Visualizador gráfico de entradas tipo arcade para joystick o teclado, diseñado como overlay para emuladores. Perfecto para tutoriales de juegos de pelea, demostraciones de habilidad o como herramienta de entrenamiento.

## 📌 Características

- El archivo de configuración en "~/HUDO.json".
- Soporta joystick y teclado.
- Transparencia total.

## 📋 Estado actual del proyecto (Versión 1)

Se ha reescrito todo el proyecto en C# para un soporte multiplataforma.

> Me gusta python, pero compilarlo es un dolor de cabeza

### Por Hacer

1. Crear una UI para la configuración
2. Usar sprites para representar los botones
3. Reconocimiento de combos comunes

## ⚙️ Compilación

No olvides descargar las dependencias de raylib primero:
https://github.com/raysan5/raylib/wiki/

### Pre-requisitos

- dotnet10 sdk

```bash
#Clonar el repositorio
git clone https://github.com/MayorTom4815/HUDOveray.git

#Cambiar a la carpeta del proyecto
cd HUDOveray

#Compilar
dotnet build -c release --os <tu-distribución>
```

## 👾 Créditos

Este proyecto es un fork de [hud_overlay](https://github.com/Cat-Not-Furry/hud_overlay) por Cat-Not-Furry. Esto fue desarrollado con amor para los fighting games.

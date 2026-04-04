# Taller_DesarrolloTerrenos
## 📌 Descripción del proyecto

El Taller consiste en el desarrollo de un entorno 3D en Unity basado en el concepto de un **juego de granja**, donde el jugador puede explorar el terreno, observar cultivos, interactuar visualmente con el entorno y recorrer diferentes zonas como lagos, casas e invernaderos.

El objetivo principal es representar un escenario interactivo utilizando herramientas básicas de Unity como terrenos, assets, físicas y scripts de movimiento.

---

## 🎮 Concepto del juego

El escenario está inspirado en juegos de granja, donde el jugador cultiva, recolecta recursos y progresa. En esta implementación:

- Se representa un mundo con cultivos (sandías, tomates, etc.)
- Existen elementos como cofres que simbolizan recompensas
- Hay zonas como lagos, casas, invernaderos y vegetación
- Se utilizaron assets para enriquecer visualmente el entorno

---

## 🧍 Personaje

El personaje principal está construido mediante una jerarquía de objetos (cubos), representando:

- Cuerpo
- Piernas
- Brazos

Además, cuenta con:

- `Rigidbody` → para físicas
- `Capsule Collider` → para colisiones
- Restricciones de rotación → evita movimientos no deseados

---

## 🎥 Cámara

La cámara sigue al personaje permitiendo una vista general del entorno mientras se navega por la escena.

---

## 🕹️ Controles

| Acción            | Tecla              |
|------------------|------------------|
| Mover atrás      | Flecha ↓         |
| Mover adelante   | Flecha ↑         |
| Girar izquierda  | Flecha ←         |
| Girar derecha    | Flecha →         |
| Saltar           | Barra espaciadora |

---

## 🌍 Elementos del entorno

Dentro de la escena se pueden encontrar:

- 🌊 Lagos con objetos representativos (patos)
- 🌾 Cultivos distribuidos en el terreno
- 🏡 Casas y estructuras
- 🌳 Vegetación variada
- 🎁 Cofres (representan recompensas)
- ⛰️ Montañas y relieve generado con el sistema de terrenos de Unity(texturas)

---

## ▶️ Cómo ejecutar el proyecto

1. Abrir el proyecto 
2. Dar play en la escena principal

---

## 🧭 Cómo navegar en la escena

- Usa las flechas del teclado para moverte
- Explora las diferentes zonas del mapa
- Observa los elementos como cultivos, lagos y estructuras
- Salta con la barra espaciadora para interactuar con el entorno

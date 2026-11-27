# 🕵️‍♂️ Catch Me If You Can

Prototipo 3D de sigilo (*Stealth Top-Down*) desarrollado en **Unity 6 (URP)** y **C#** para la Evaluación III de la asignatura **Gestión de Proyecto** (Ingeniería en Realidad Virtual y Diseño de Juegos Digitales — UBO).

<img width="1920" height="1080" alt="Catch Me If You Can" src="https://github.com/user-attachments/assets/e234126a-6030-4b8d-ba7e-a17b2433cdfd" />


---

## 📋 Descripción y Objetivo Técnico
**Catch Me If You Can** es una experiencia táctica de infiltración donde el jugador debe observar las rutas de patrullaje, evitar los conos de luz de los guardias y recolectar **4 botines** para desbloquear la salida.

El objetivo técnico del proyecto es implementar navegación autónoma (`NavMeshAgent`) y percepción sensorial realista en agentes enemigos dentro de un entorno cerrado con obstáculos, evitando detecciones falsas a través de murallas mediante filtrado angular y `Physics.SphereCast`.

---

## ⚙️ Sistemas Implementados
* **Movimiento Top-Down (`PlayerController.cs`):** Control en 8 direcciones con `Rigidbody.linearVelocity` y vector normalizado para mantener velocidad constante en diagonal.
* **Inteligencia Artificial (`GuardiaIA.cs`):** Máquina de estados simple (*Patrullar*, *Perseguir* y *Perder Rastro* con `agent.ResetPath()`), navegación en bucle por *waypoints* y detección mediante distancia, cono de 60° y `SphereCast` a la altura del pecho.
* **Progresión y Puerta Secreta (`GameManager.cs`):** Recolección desacoplada por `Tags` (`Botin`, `Salida`). Al recoger 3 botines se desactiva la muralla que protege el 4.º botín, habilitando la extracción.
* **Interfaz Procedural (`MenuPrincipal.cs` / `GameManager.cs`):** Generación dinámica por código de los menús de Inicio, Pausa (`ESC`) y Fin de Nivel gestionados con `Time.timeScale`.

<img width="1152" height="648" alt="Catch Me If You Can" src="https://github.com/user-attachments/assets/fc449188-2956-4ad7-8a1a-7fc8d0453300" />


---

## 🏗️ Arquitectura del Proyecto
El código está dividido en 4 scripts independientes bajo el principio de responsabilidad única:
1. `MenuPrincipal.cs`: Construye la UI inicial y carga la escena principal mediante `SceneManager`.
2. `PlayerController.cs`: Gestiona el input del jugador y el desplazamiento físico.
3. `GameManager.cs`: Controla el conteo de botines, apertura de puerta secreta, condición de victoria y pausa.
4. `GuardiaIA.cs`: Controla la navegación `NavMesh`, el sensor de visión y el reinicio al capturar al jugador.

---

## 🚀 Cómo Ejecutar el Proyecto
1. Ve a mi [itch.io](https://kenaiichikito.itch.io/catch-me-if-you-can)
2. Descarga el .zip.
3. Descomprimelo y ejecuta el .exe llamado Catch-Me-If-You-Can.exe
4. Y listo
# Disclaimer: Recordar que esto es solo un prototipo de juego rapido el cual no esta completo, es solo 1 nivel para poder hacer revision de conocimientos.

### Controles
* **W A S D / Flechas:** Mover al jugador.
* **ESC:** Pausar / Reanudar partida.

---


## 🤖 Declaración de Uso de IA y Referencias
* **Uso de Asistentes de IA:** Se utilizó apoyo de **Gemini (IA)** para la generación procedural de los elementos de interfaz UI (`Canvas`, paneles y botones en `GameManager` y `MenuPrincipal`) por tiempo acotado de desarrollo, así como apoyo puntual en el reemplazo de `Raycast` por `Physics.SphereCast` y la visualización con `Gizmos`. Toda la integración, ajuste de parámetros y pruebas fueron realizados por el autor.
* **Tutoriales de referencia:**
  * [Patrullaje por puntos con NavMeshAgent en Unity]([https://youtube.com](https://www.youtube.com/watch?v=Rnalcmoqs_U))
  * [Cono de visión y detección con Raycast / LayerMask]([https://youtube.com](https://www.youtube.com/watch?v=j1-OyLo77ss))
  * [Movimiento Top-Down con Rigidbody]([https://youtube.com](https://www.youtube.com/watch?v=tFblCEFQoTs))
  * [Recolección por Trigger]([https://youtube.com](https://www.youtube.com/watch?v=-4GDzNz2t8M))

---

## 👤 Autor y Enlaces
* **Juan Gómez Cornejo** — Ingeniería en Realidad Virtual y Diseño de Juegos Digitales (UBO)
* **Demo jugable (Itch.io):** [https://itch.io](https://kenaiichikito.itch.io/catch-me-if-you-can)
* **Portafolio Web:** [https://github.io](https://kenaiichikito.github.io/JGCPortfolio/)
*  **Behance del prototipo:** https://www.behance.net/gallery/259096901/Catch-Me-If-You-Can

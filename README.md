# Circuito arcade 3D

Materia: Lenguajes de Programación | Periodo: 2026-2 | Estado: Completado

Circuito de montaña con conducción arcade, avalanchas y un indicador de vida.

## Equipo de trabajo

- [Bryan Grogan](https://github.com/BryanGrogan24)

## Capturas / Demo

![Circuito arcade 3D · vista principal](docs/screenshots/main.png)

**Demostración propuesta.** Usar acelerador y freno, recorrer una curva y comprobar la respuesta del HUD al chocar con una roca.

## Funcionalidad

- [x] Controlar el vehículo y recorrer la pista. [Commit 5796ab1](https://github.com/BryanGrogan24/ProyectoUnity3D-/commit/5796ab14f62c3c8c5b6c72f44ec842981fed8194)
- [x] Integrar caída de rocas, daño e indicadores de conducción. [Commit 4c30854](https://github.com/BryanGrogan24/ProyectoUnity3D-/commit/4c30854f7c4f005c74a2323e5096c8280a8cead7)

## Tecnologías

`Unity 6000.6.8f1` | `C#` | `Física 3D`

## Ejecución

Con Git instalado y acceso al repositorio, partir de un directorio nuevo.

```bash
git clone https://github.com/BryanGrogan24/ProyectoUnity3D-.git proyecto
cd proyecto
```

Instalar Unity 6000.6.8f1. Abrir la raíz desde Unity Hub y cargar `Assets/Scenes/Prototype 1.unity`. Si Hub requiere un manifiesto de paquetes, crear un proyecto 3D de prueba de la misma versión e importar los recursos y ajustes en una copia. El repositorio contiene Assets y ProjectSettings, sin Packages. Resolver dependencias antes de pulsar Play.

## Métricas de Progreso

| Indicador | Valor |
|---|---|
| Commits totales | 2 |
| Issues / PRs fusionados | 0 / 0 |
| Cobertura de pruebas | Sin porcentaje verificado |
| Última actualización | 2026-12-10 |

Corte del 17 de diciembre de 2026 sobre [`main` · 4c30854](https://github.com/BryanGrogan24/ProyectoUnity3D-/commit/4c30854f7c4f005c74a2323e5096c8280a8cead7). El recuento incluye los commits alcanzables desde esa revisión, incluidos los del equipo. Las incidencias y los PR corresponden al repositorio completo.

## Reflexión y Aprendizajes

**Habilidad y conceptos aplicados.** Separar el control del vehículo, el daño y la interfaz facilita comprobar cada comportamiento. Una colisión prolongada puede contabilizar varios impactos si la lógica de daño depende de cada fotograma.

**Qué funcionó bien.** El HUD proporciona una señal inmediata para relacionar los obstáculos con el estado del vehículo.

**Qué se podría mejorar.** Guardar el manifiesto de paquetes y probar el daño por impacto a diferentes tasas de fotogramas.

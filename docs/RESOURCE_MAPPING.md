# Correspondencia de recursos

Verificada en la copia integrada el 2 de diciembre de 2026. Los identificadores son los del Inspector en `Assets/Escenas/Historia.unity`, no nombres inventados a partir del texto narrativo.

| Identificador Yarn | Archivo importado | Uso y estado |
| --- | --- | --- |
| `Cuarto` | `Assets/Fondos/CUARTO.png` | Fondo conectado a `ControladordeEscenas`; se vio en Play Mode. |
| `Casa` | `Assets/Fondos/CASA.png` | Exterior de la casa; se usa durante el trayecto. No corresponde a la sala interior del cierre. |
| `Estacionamiento1` | `Assets/Fondos/Estacionamiento_1.png` | Fondo conectado; comando tras el minijuego. |
| `Escaleras1` | `Assets/Fondos/Escaleras_1.png` | Fondo conectado; encuentro con Azrael. |
| `Salon1` | `Assets/Fondos/Salon_1.png` | Fondo conectado; entrada y regreso al salón. |
| `Explanada` | `Assets/Fondos/uAG.png` | Fondo conectado en `escenarioA`. |
| `ANormal`, `AMolesto`, `AFeliz` | `Assets/Personajes/SPRITE SHEET AZRAEL.png` | Expresiones conectadas en `ControladordeSprites`; comandos activos. |
| `MNormal`, `MNervioso`, `MApenado` | `Assets/Personajes/SPRITE SHEET MARCOS.png` | Expresiones conectadas; no hay comandos activos para ellas en el capítulo actual. |
| `VNormal`, `VPreocupado`, `VApenado`, `VCacheteado` | `Assets/Personajes/SPRITE SHEET VALENTINO.png` | Expresiones conectadas; no hay comandos activos para ellas en el capítulo actual. |
| `ID_Azrael` | `Assets/Cinematicas/ID_Azrael.PNG` | Conectado a `CinematicaActual`, inicialmente oculto; orden de aparición pendiente. |

`PersonajeActual` usa `Assets/Animaciones/Personajes/Personaje Actual.controller`; el estado inicial se ajustó a `Normal` y se conservaron los triggers `normal`, `entraDerecha`, `seDesaparece`, `fueraFoco`, `seCae`. La copia `Assets/Animaciones/Personajes/Desaparece.anim` y ese controlador proceden de `C:\Users\darkcubit\Downloads\PersonajesCorregido\Personajes`; sus `.meta` existentes se conservaron. Las demás animaciones de esa carpeta coincidían con las ya integradas. No se han probado visualmente todas las transiciones.

## Audio

`C:\Users\darkcubit\Downloads\SFX.prefab` se copió como `Assets/TecoMenuIntegration/Audio/Narrative/SFX_Source.prefab` para referencia. `NarrativeSfxImporter` comparó sus fuentes con el único `ControladorDeAudio` de Historia y añadió `text-pencil` y `char_crowd_surprised_gasp_01`. El análisis de 111 nombres únicos del prefab encontró `.meta` de sus clips; dos fuentes comparten nombre de alarma. `ControladorAudio.PlaySfx` y `StopSfx` reciben el nombre exacto de la fuente. Ahora el Yarn activa alarma, lluvia, música, motor, café, abrigo y persecución con las fuentes existentes. La reproducción de música y lluvia se observó en `AudioSource` durante las siete rutas; falta una prueba auditiva de mezcla y volumen.

Los efectos de interfaz se asignan en `Assets/TecoMenuIntegration/ScriptableObjects/UIAudioProfile.asset`; `UIAudioManager` reproduce hover, clic, confirmar, cancelar, error, guardar, cargar y navegación. `MenuMusicController` usa `Assets/TecoMenuIntegration/Audio/unlocking_the_moonOGG.ogg`. Los ajustes se guardan con `MenuPreferences`.

## Parking, interfaz y galería

`Assets/ParkingChaos/Scenes/Gameplay.unity` y `Assets/ParkingChaos` proceden de la copia de Descargas. Los archivos `Assets/Settings/UniversalRP.asset` y `Renderer2D.asset` resuelven el renderizado 2D del minijuego. `ParkingNarrativeBridge` conecta Yarn con `GameManager.Completed`, oculta Historia durante la escena aditiva y restaura sus renderizadores al volver. La vista del estacionamiento y el regreso a `LlegandoAUni` se observaron.

El menú vive en `Assets/TecoMenuIntegration/Scenes/01_MainMenu.unity`; HUD y pausa en `Assets/TecoMenuIntegration/Resources/TecoStoryUI.prefab`. `VisualRefresh` aplica Comfortaa SDF y arte de `Assets/TecoMenuIntegration/Art/QuickSave`. El papel de confirmación usa `Recurso 41.png` para evitar los botones impresos en `Mesa de trabajo 8.png`; se comprobó en Game View. `GalleryDatabase.asset` aún tiene listas de ilustraciones y personajes vacías: no hay coleccionables ni condiciones reales que mapear. Sofí y Paula no tienen identificadores de expresión comprobados en la lista de `ControladordeSprites`.

## Recuperación de Descargas (2 de diciembre de 2026)

Se localizaron los archivos exactos `FONDO-20261202T183318Z-1-001.zip` y `Sonido-20261202T183233Z-1-001.zip` y sus directorios ya descomprimidos en Descargas. Los originales se inspeccionaron en modo lectura. Los 21 PNG utilizables de FONDO y los 173 clips válidos de Sonido coinciden byte a byte por SHA-256 con recursos ya importados en esta copia. **Recuperados/copias nuevas: 0**; no se tocaron `.meta` ni GUID existentes. Hay tres PNG vacíos (0 bytes) en FONDO; no se importaron.

Se corrigieron vínculos narrativos a fondos ya existentes: `Auditorio2` para el encuentro con Valentino; `Cafeteria1`, `Explanada`, `Cafeteria2` y `BanoHombres2` para la persecución; `Enfermeria`, `Auditorio1` y `Cuarto` según la bifurcación y el cierre. Los siete recorridos se comprobaron con el controlador de fondos real en Play Mode. `CASA.png` muestra la fachada exterior y `CUARTO.png` el dormitorio. **Pendiente:** ilustración de la sala interior durante la conversación con la madre en `Capitulo1_Final`; el usuario confirmó que todavía no existe. Se mantiene la transición en negro en esa sección para evitar mostrar la fachada como interior. El capítulo vuelve a `Cuarto` al preparar la cama.

Los audios vinculados por comandos del Yarn están registrados en `Historia.unity`; el sonido de notificación `ui_phone_notification_01` se usa en el teléfono. La prueba visual mostró los mensajes condicionales de Valentino y Marcos. No se ha realizado una escucha sistemática de voces, música, ambiente y efectos, por lo que su calidad audible sigue pendiente de evaluación. El guion externo de jugabilidad al que se aludía no apareció como archivo adjunto; la comparación de indicaciones se hizo contra `Introduccion.yarn` y los requisitos escritos.


## Corrección de expresiones vocales — 2 de diciembre de 2026

Se diagnosticó que las voces estaban importadas y conectadas en Historia, pero sus indicaciones eran comentarios del Yarn. Se añadieron 24 órdenes play_sfx con clips originales de T/N, Azrael, Marcos, Paula y Valentino en los momentos identificados. El diálogo y las órdenes previas se compararon con el respaldo y permanecen iguales. El detalle de nodos y clips está en `docs/VOICE_CUES.md` (desde docs: `VOICE_CUES.md`). No se modificaron el controlador de audio, los ajustes del usuario ni los recursos originales.

Validación: siete variantes A–G registraron `TECO_VOICES_PROBE_OK` y el recorrido completo `TECO_CHAPTER_PROBE_ALL_OK` en Play Mode. La comprobación observó clips no vacíos reproduciéndose con volumen positivo y sin mute; no es una escucha de altavoces. La primera prueba comprobaba únicamente al presentar líneas y no alcanzaba a observar el gasp breve anterior a una espera de dos segundos; se amplió a los fotogramas durante la espera y se repitió. El aislamiento de partidas se restauró a False. HUMP2 de T/N sigue pendiente de correspondencia segura; no se usaron voces de otro personaje como sustituto. Los clips de Sofí siguen sin momentos de reproducción inequívocos especificados.

# Sesión de integración — 2 de diciembre de 2026

## Objetivo y estado inicial

Continuar la **copia integrada** de Dani en Unity 6.6, preservar el Yarn existente y hacer prioritarios capítulo 1, Parking Chaos y guardado. El proyecto ya tenía menú, HUD, ranuras y puente de guardado, pero el guion todavía usaba un marcador de estacionamiento y el renderizado inicial y el minijuego no estaban verificados. Los originales de `G:`, `TecoLoveStory_Yarn`, Parking Chaos y Descargas se trataron como sólo lectura. Se usaron los puntos de restauración de `MigrationEvidence/RestorePoints`.

## Archivos y recursos modificados

- `Assets/Dialogo/Introduccion.yarn`: sustitución técnica del marcador de estacionamiento y órdenes visuales para identificadores existentes, sin reescribir diálogo ni valores de afinidad.
- `Assets/Escenas/Historia.unity`, `Assets/Scripts/ControladorEscenas.cs`, `ControladorSprites.cs`: renderizadores iniciales y captura/restauración del estado visual.
- `Assets/TecoMenuIntegration/Scripts/Save/StorySaveSystem.cs`, `StorySaveBridge.cs`, `ParkingNarrativeBridge.cs`: guardado visual y comando Yarn de Parking compatible con Yarn Spinner 3.3.2; ocultación temporal de Historia y autoguardado después de la victoria.
- `Assets/Animaciones/Personajes/Desaparece.anim` y `Personaje Actual.controller`: versiones corregidas de Descargas, con `.meta` preservados.
- `Assets/TecoMenuIntegration/Audio/Narrative/SFX_Source.prefab`: copia del prefab de referencia. `Historia.unity` recibió sólo las dos fuentes ausentes.
- `Assets/ParkingChaos`, `Assets/Settings/UniversalRP.asset` y `Renderer2D.asset`: integración de la escena 8 bits y su renderizador. `ProjectSettings/EditorBuildSettings.asset` habilita menú, Historia y Gameplay.
- `Assets/TecoMenuIntegration/Editor/VisualRefresh.cs`, `Assets/TecoMenuIntegration/Scenes/01_MainMenu.unity` y el prefab UI: papel liso en la confirmación para evitar botones impresos superpuestos; Comfortaa y arte de carga.
- `MASTER_CONTEXT.md`, `AGENTS.md` y `docs/*`: continuidad, mapas, informe y manual.

## Decisiones y problemas resueltos

Yarn 3.3.2 rechazó el delegado de instancia de `play_parking_minigame` por número de argumentos; el comando se registró con `Func<YarnTask>` local. Parking Chaos cargaba con vista negra porque la configuración de calidad apuntaba a un asset URP 2D ausente; se copiaron ese asset y su Renderer2D desde el proyecto original de Descargas, sin alterar el original. La vista del estacionamiento también quedaba tapada por los renderizadores de Historia; el puente ahora los desactiva temporalmente y restaura sus estados. El diálogo de confirmación usaba una ilustración que contenía botones dibujados; se sustituyó por el papel liso del mismo conjunto gráfico. Una llamada a `EditorApplication.SaveProject()` falló al compilar y se retiró; el último build no presenta ese error.

## Pruebas reales y límite

Se observaron inicio sin sprites prematuros, fondo `Cuarto`, Parking 8 bits visible, retorno a `LlegandoAUni` con `$cocheEstacionado=true`, carga de ranura 1, guardado manual de ranura 2, Continuar y un JSON de autoguardado con estado visual. La confirmación `Salir` se mostró sin superposición y `Cancelar` volvió al menú. La auditoría estática del Yarn encontró 29 nodos incluyendo `Pruebas`, 35 saltos y 0 destinos ausentes. Después de la corrección de confirmación, Unity registró `TECO_BUILD_SMOKE_OK` con las tres escenas y 239781546 bytes reportados; no se ejecutó interactivamente ese build. La comparación directa del original de Dani dio 643/643 hashes iguales.

No se han recorrido todas las opciones hasta `Capitulo1_Final`; tampoco se ha comprobado de oído el SFX, la carga con renderizadores visibles, todos los reintentos de Parking ni el ejecutable reciente. La galería no dispone de datos de desbloqueo. Estos límites están detallados en `docs/TEST_REPORT.md`.

## Continuación

Dejar Unity abierto en la escena de menú para que el propietario la vea. Antes de nuevas escrituras de prueba, activar partidas aisladas. Priorizar un recorrido real completo del capítulo y sus bifurcaciones, verificar visibilidad/afinidades y corregir cualquier fallo reproducible; después comprobar audio y ejecutable. Desactivar partidas aisladas al finalizar. Mantener el Yarn existente como fuente narrativa, con cambios técnicos puntuales y sin modificar el texto literario.

## Continuación del mismo día: prueba de rutas

Se revisó `ChapterFlowProbe.cs`, la última compilación, la consola (0 errores y 8 advertencias de API obsoleta antes de iniciar) y estos documentos. El probe se compiló y ejecutó la ruta A de Valentino hasta `Capitulo1_Final`. Al pedir B sin salir de Play Mode apareció un fallo real: el registro global de comandos de Yarn Spinner conservaba `play_parking_minigame` enlazado al puente destruido de la escena anterior. Se añadió `StorySaveBridge.OnDestroy` para quitar ese comando al descargar Historia. Después de recompilar, se ejecutaron A y B consecutivamente en el mismo Play Mode, ambas con `TECO_CHAPTER_PROBE_OK`, 16 nodos y 6 elecciones. La A pasó por `Valentino_AceptarNumero` y `escenarioA`; la B por `Valentino_UltraRechazarlo` y `escenarioB`. El JSON aislado de B guardó `$afinidadValentino=-2` y `$cocheEstacionado=true` en `Capitulo1_Final`. La preferencia de aislamiento regresó a `False` en ambas.

Esta prueba usa el `DialogueRunner` y comandos reales, pero omite la presentación de líneas y declara el estacionamiento ya completado; no sustituye una partida manual completa. Faltan las demás ramas, cargas con sprite visible y ejecución interactiva del build. El ejecutable Windows se regeneró después de la corrección: `Build Finished, Result: Success`, `TECO_BUILD_SMOKE_OK`, 239782058 bytes reportados, con menú, Historia y Parking.

La comprobación final del registro encontró 0 errores nuevos después de ese build y `TECO_CHAPTER_PROBE_ISOLATED_SAVES_RESTORED False`. Unity 6.6 quedó abierto en Play Mode mostrando el menú integrado para el propietario.

## Continuación: recursos originales y cierre

Se localizaron en Descargas los dos ZIP exactos `FONDO-20261202T183318Z-1-001.zip` y `Sonido-20261202T183233Z-1-001.zip` y sus carpetas ya descomprimidas. Se inspeccionaron sin modificar originales. Los 21 PNG utilizables y 173 audios válidos coinciden por SHA-256 con los recursos ya importados; se recuperaron **0 archivos** y no se duplicaron ni tocaron `.meta`. Tres PNG de FONDO están vacíos. La sala interior de casa no existe aún, confirmado por el usuario; `CASA.png` es exterior y `CUARTO.png` dormitorio.

Se corrigió `Introduccion.yarn` para mostrar fondos de las dos rutas de Valentino y de la persecución, activar música, lluvia y efectos originales, conservar el tramo de sala en negro y mostrar `Cuarto` al dormir. Los marcadores de personalización y café quedaron como comentarios, sin aparecer en pantalla. La pantalla de nombre original escribe `$tn` antes de `Start`; una partida aislada guardó `María José` en JSON. Se creó la interfaz del teléfono con arte original, mensajes condicionados por contacto con Valentino y Marcos, notificación, final y regreso al menú. El primer botón del teléfono usaba una imagen que llevaba «Nueva partida» impreso; se reemplazó por `opcion.png` con texto dinámico y se volvió a probar visualmente.

`ChapterFlowProbe` recorrió siete variantes A–G con `DialogueRunner` y comandos reales; la segunda pasada registró `TECO_CHAPTER_PROBE_ALL_OK`. El probe verificó fondos, variables, música y lluvia en `AudioSource`; el teléfono se abrió en una prueba visual de la ruta G, mostró ambos mensajes con `María José`, cambió a `FIN DEL CAPÍTULO 1` y volvió al menú. La prueba sigue omitiendo la presentación de líneas y da por ganado Parking Chaos. No hubo escucha sistemática ni recorrido manual completo. El ejecutable de `MigrationEvidence/BuildSmoke` es anterior a estos cambios y no es una versión final.

Se recompiló una vista previa Windows después de estos cambios. `Logs/Editor.log` registró `Build Finished, Result: Success` y `TECO_BUILD_SMOKE_OK` con 243761218 bytes. El archivo está en `MigrationEvidence/BuildSmoke/TecoLoveStory.exe` con su carpeta de datos. Se inició el proceso de prueba, pero la ventana no fue accesible mediante el inventario del escritorio; se cerró la instancia lanzada y no se afirma haber probado su menú. Para continuar: obtener el fondo original de sala cuando se produzca, incorporarlo al controlador y sustituir el negro; realizar escucha y partida manual completa; probar carga con personaje visible y ejecutar visualmente el `.exe`. En el editor quedó visible el menú y `TECO_ISOLATED_SAVES OFF`.


## Corrección de expresiones vocales — 2 de diciembre de 2026

Se diagnosticó que las voces estaban importadas y conectadas en Historia, pero sus indicaciones eran comentarios del Yarn. Se añadieron 24 órdenes play_sfx con clips originales de T/N, Azrael, Marcos, Paula y Valentino en los momentos identificados. El diálogo y las órdenes previas se compararon con el respaldo y permanecen iguales. El detalle de nodos y clips está en `docs/VOICE_CUES.md` (desde docs: `VOICE_CUES.md`). No se modificaron el controlador de audio, los ajustes del usuario ni los recursos originales.

Validación: siete variantes A–G registraron `TECO_VOICES_PROBE_OK` y el recorrido completo `TECO_CHAPTER_PROBE_ALL_OK` en Play Mode. La comprobación observó clips no vacíos reproduciéndose con volumen positivo y sin mute; no es una escucha de altavoces. La primera prueba comprobaba únicamente al presentar líneas y no alcanzaba a observar el gasp breve anterior a una espera de dos segundos; se amplió a los fotogramas durante la espera y se repitió. El aislamiento de partidas se restauró a False. HUMP2 de T/N sigue pendiente de correspondencia segura; no se usaron voces de otro personaje como sustituto. Los clips de Sofí siguen sin momentos de reproducción inequívocos especificados.

La vista previa Windows se recompiló tras conectar las voces: TECO_BUILD_SMOKE_OK, 243762578 bytes, tres escenas. Ejecutable: MigrationEvidence/BuildSmoke/TecoLoveStory.exe. No se probó de oído esta compilación; se verificó reproducción en Unity Editor.


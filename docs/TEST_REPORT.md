# Informe de pruebas — 2 de diciembre de 2026

Proyecto: `UnityProyectoDaniYay_MenuIntegration`, Unity 6000.6.6f1, Yarn Spinner Unity 3.3.2. Las pruebas del Editor con escrituras de partida usaron `MigrationEvidence/IsolatedTestSaves`; ese modo quedó desactivado al terminar. No se borraron ni sobrescribieron partidas reales. Una compilación satisfactoria sólo valida compilación y empaquetado.

| Área | Estado | Evidencia y límite |
| --- | --- | --- |
| Importación de Yarn | Superada | `YarnImporter` y `YarnProjectImporter` sin error de sintaxis tras los cambios. `node MigrationEvidence/audit_narrative.js`: 29 nodos contando `Pruebas`, 35 saltos, 0 destinos ausentes. Es auditoría estática. |
| Inicio y renderizado | Superada | `PersonajeActual` y `CinematicaActual` activos, con Sprite Renderer desactivado. Log `TECO_NARRATIVE_RENDER_OK`; no aparecieron prematuramente en Play Mode. |
| Fondo inicial | Superada | `set_bg` cambió el fondo a `Cuarto` al entrar en `IntroduccionTN`, observado en Game View. |
| Personajes y cinemáticas durante todas las rutas | Pendiente | Se conectaron las expresiones de Azrael, pero no se recorrieron y fotografiaron todas las apariciones, salidas ni cargas con un renderizador visible. No hay aparición activa de `ID_Azrael` en Yarn. |
| Parking Chaos desde Yarn | Superada en una partida observada | `<<play_parking_minigame>>` cargó la escena de 8 bits con coches, tráfico, plazas y reloj. Tras una victoria observada, Historia volvió a `LlegandoAUni`, con `$cocheEstacionado=true` en JSON aislado. Reintentos y pérdida no se probaron sistemáticamente. |
| Autoguardado y carga | Superada para los casos observados | Autoguardado después de Parking; carga desde ranura 1 reabrió `LlegandoAUni` con la variable verdadera. Un registro nuevo de `IntroduccionTN` contiene estado visual. |
| Guardado manual y Continuar | Superada para los casos observados | Guardar en ranura 2 preservó `$cocheEstacionado=true`; Menú principal → Continuar volvió a `LlegandoAUni`. No se ha probado reinicio del ejecutable tras esa escritura. |
| Compatibilidad de partidas antiguas | Parcial | El lector acepta registros versión 1 sin los campos visuales nuevos; falta una prueba interactiva específica con una partida antigua real. |
| Estado de audio | Parcial | Las fuentes originales ya estaban importadas. Yarn ahora activa música, lluvia y efectos; el probe observó `AudioSource.isPlaying` de Sunflowers y lluvia en siete rutas. Falta escucha sistemática de mezcla, volumen, detención y voces. |
| Ajustes y galería | Parcial | Se observó la interfaz y la persistencia visual de valores del menú en una prueba anterior. La base de galería está vacía, por lo que no hay desbloqueos probables. |
| Confirmación de salida | Superada | En Game View se abrió `Salir`, el panel mostró texto y botones sin arte superpuesto, y `Cancelar` devolvió al menú sin cerrar el juego. |
| Build Windows | Compilación actual de vista previa | Se recompiló después de nombre, fondos, audio y teléfono. `TECO_BUILD_SMOKE_OK` al final de `Logs/Editor.log`, 3 escenas y 243761218 bytes reportados. Falta comprobación interactiva del ejecutable y la ilustración de sala. |
| Integridad del original Dani | Superada | Comparación directa de 643 hashes SHA-256 de `G:` contra la línea base: 0 diferencias. |
| Recorridos de Valentino hasta `Capitulo1_Final` | Superada con límites | `ChapterFlowProbe` ejecutó siete variantes A–G, incluidas persecución y rechazo extremo, con `DialogueRunner` real. Último `TECO_CHAPTER_PROBE_ALL_OK` en `Logs/Editor.log`, con secuencias de fondos, variables, música y lluvia observadas. El probe omitió presentación de líneas y marcó el coche como estacionado. |
| Nombre personalizado y guardado | Superada en caso observado | Pantalla de nombre validó blanco y aceptó `María José`; un JSON aislado de la ranura 3 guardó `$tn` y `node=Start`. No se alteraron partidas reales. |
| Teléfono y cierre | Superada en caso observado | En Play Mode se vio el icono original, los mensajes de Valentino y Marcos con `María José`, el botón `Terminar capítulo`, `FIN DEL CAPÍTULO 1`, `Volver al menú` y el regreso al menú. El probe verificó condiciones de mensajes para siete rutas. |
| Fondos de Descargas | Parcial por recurso inexistente | 21 PNG utilizables coinciden por SHA-256 con los ya importados. Se corrigieron los fondos de ambas rutas y la persecución. La sala interior de casa no existe aún; confirmado por el usuario. Se conserva transición negra durante diálogo con la madre. |
| Audio de Descargas | Inventario superado; escucha pendiente | 173 clips válidos coinciden por SHA-256 con los importados; recuperados 0 y duplicados 0. Referencias de Yarn vinculadas a fuentes existentes. |

En la primera ejecución consecutiva de las rutas A/B, Yarn Spinner 3.3.2 conservaba globalmente el delegado `play_parking_minigame` de la escena anterior. `StorySaveBridge.OnDestroy` ahora lo retira al descargar Historia. Se recompiló y se repitieron A y B; posteriormente se ampliaron y pasaron las siete rutas A–G. En una primera pasada B falló porque `Enfermeria` se activaba después de la última línea y antes del `jump`; se adelantó la orden y la segunda pasada dio `TECO_CHAPTER_PROBE_ALL_OK`. La preferencia de partidas aisladas se desactivó al terminar.

El log conserva errores históricos de iteraciones anteriores; revisar siempre su posición temporal. Persisten advertencias de API obsoleta y una advertencia intermitente del analizador Yarn por carpeta temporal ausente. Los errores 403 de servicios Unity externos no son excepciones del juego. La compilación actual terminó con `Build Finished, Result: Success` y `TECO_BUILD_SMOKE_OK`. Se inició el proceso del ejecutable, pero su ventana no apareció en el inventario accesible del escritorio; se cerró esa instancia de prueba. Por tanto, la ejecución visual del `.exe` no está verificada.

## Próxima comprobación prioritaria

Recibir e importar el fondo original de la sala cuando exista; reemplazar la transición negra sin reutilizar `CASA.png` exterior. Hacer una partida manual completa con sonido audible, probar carga con personaje visible y ejecutar visualmente la compilación Windows actual. Para cualquier nueva escritura de prueba, usar partidas aisladas y devolver la preferencia a desactivada al finalizar. El menú quedó visible en el editor con `TECO_ISOLATED_SAVES OFF`.


## Corrección de expresiones vocales — 2 de diciembre de 2026

Se diagnosticó que las voces estaban importadas y conectadas en Historia, pero sus indicaciones eran comentarios del Yarn. Se añadieron 24 órdenes play_sfx con clips originales de T/N, Azrael, Marcos, Paula y Valentino en los momentos identificados. El diálogo y las órdenes previas se compararon con el respaldo y permanecen iguales. El detalle de nodos y clips está en `docs/VOICE_CUES.md` (desde docs: `VOICE_CUES.md`). No se modificaron el controlador de audio, los ajustes del usuario ni los recursos originales.

Validación: siete variantes A–G registraron `TECO_VOICES_PROBE_OK` y el recorrido completo `TECO_CHAPTER_PROBE_ALL_OK` en Play Mode. La comprobación observó clips no vacíos reproduciéndose con volumen positivo y sin mute; no es una escucha de altavoces. La primera prueba comprobaba únicamente al presentar líneas y no alcanzaba a observar el gasp breve anterior a una espera de dos segundos; se amplió a los fotogramas durante la espera y se repitió. El aislamiento de partidas se restauró a False. HUMP2 de T/N sigue pendiente de correspondencia segura; no se usaron voces de otro personaje como sustituto. Los clips de Sofí siguen sin momentos de reproducción inequívocos especificados.

La vista previa Windows se recompiló tras conectar las voces: TECO_BUILD_SMOKE_OK, 243762578 bytes, tres escenas. Ejecutable: MigrationEvidence/BuildSmoke/TecoLoveStory.exe. No se probó de oído esta compilación; se verificó reproducción en Unity Editor.


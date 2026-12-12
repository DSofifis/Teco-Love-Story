# Mapa de Yarn — capítulo 1

Estado comprobado el 2 de diciembre de 2026. Fuente: `Assets/Dialogo/Introduccion.yarn` dentro de esta copia integrada. `Assets/Dialogo/Pruebas.yarn` contiene un nodo de prueba adicional y no forma parte del recorrido de producción. El texto literario y los valores de afinidad no se cambiaron.

## Recorrido

```mermaid
flowchart TD
  Start --> IntroduccionTN --> YendoEnCocheAUni --> LlegandoAUni --> PrimerEncuentroAzrael
  PrimerEncuentroAzrael --> Azrael_LeSigoContestando --> EntrarAlSalon
  PrimerEncuentroAzrael --> Azrael_VoyParaElSalon --> EntrarAlSalon
  PrimerEncuentroAzrael --> Azrael_MeHagoLaLastimada --> EntrarAlSalon
  EntrarAlSalon --> EquipoConMarcos
  EquipoConMarcos --> Marcos_TnVaConMarcos --> PrimerEncuentroConSofi
  EquipoConMarcos --> Marcos_TnEspera --> PrimerEncuentroConSofi
  EquipoConMarcos --> Marcos_Ignorar --> PrimerEncuentroConSofi
  PrimerEncuentroConSofi --> TnVuelveAlSalonCap1 --> PrimerEncuentroValentino
  PrimerEncuentroValentino --> Valentino_NoPasaNada
  PrimerEncuentroValentino --> Valentino_Reclamarle
  Valentino_NoPasaNada --> Valentino_AceptarNumero --> escenarioA
  Valentino_NoPasaNada --> Valentino_DeclinarNumero --> escenarioA
  Valentino_NoPasaNada --> Valentino_DarExcusa --> escenarioA
  Valentino_Reclamarle --> Valentino_Ceder --> escenarioA
  Valentino_Reclamarle --> Valentino_Rechazarlo --> escenarioA
  Valentino_Reclamarle --> Valentino_UltraRechazarlo --> escenarioB
  escenarioA --> Capitulo1_Final
  escenarioB --> Capitulo1_Final
```

`variables` declara valores y no es una escena jugable. Las tres opciones dentro de `EntrarAlSalon` vuelven al mismo nodo `EquipoConMarcos` sin un salto por opción. El grafo tiene 28 nodos de producción. La auditoría estática contó 29 incluyendo `Pruebas`, 35 instrucciones `jump` y ningún destino inexistente. El probe ejecutó siete variantes de Valentino hasta `Capitulo1_Final` en Play Mode; omite la presentación de líneas y da por ganado el estacionamiento.

## Decisiones, estado y condiciones

| Nodo | Opciones y efecto conservado |
| --- | --- |
| `PrimerEncuentroAzrael` | Contestar, ignorar o fingir lesión. Fingir lesión suma 2 a `$afinidadAzrael`. |
| `EntrarAlSalon` | Pedir permiso, pasar sin permiso o pasar a escondidas; las tres siguen a `EquipoConMarcos`. |
| `EquipoConMarcos` | Disculparse o no; la segunda suma 2 a `$afinidadAzrael`. Acercarse a Marcos pone `$tnTieneNumeroDeMarcos=true` y suma 2 a su afinidad; esperarlo pone `$marcosTieneNumeroDeTn=true`; irse pone `$tnTieneNumeroDeMarcos=true` y resta 2 a su afinidad. |
| `TnVuelveAlSalonCap1` | Texto condicionado por `$afinidadMarcos>=0` o `<0`. |
| `PrimerEncuentroValentino` | Decir que no pasa nada pone `$valentinoAbrigo=true` y va a `Valentino_NoPasaNada`; reclamar va a `Valentino_Reclamarle`. |
| `Valentino_NoPasaNada` | Aceptar número suma 2 a `$afinidadValentino` y pone `$tnTieneNumeroDeValentino=true`; declinar resta 2 y pone `$tnConoceEdificioValentino=true`; excusarse suma 2 y también conoce el edificio. |
| `Valentino_Reclamarle` | Ceder pone `$valentinoAbrigo=true`; rechazar pone abrigo y baño verdaderos y suma 2 a afinidad; ultra rechazar resta 2 y va a `escenarioB`. |
| `escenarioA` | Frases y ramales condicionados por `$tnBano`, `$tnTieneNumeroDeValentino` y `$tnConoceEdificioValentino`. |
| `Capitulo1_Final` | Texto condicionado por `$valentinoAbrigo`. |

Las doce variables declaradas son `$tn`, `$tnTieneNumeroDeMarcos`, `$marcosTieneNumeroDeTn`, `$tnTieneNumeroDeValentino`, `$tnConoceEdificioValentino`, `$tnBano`, `$valentinoAbrigo`, `$afinidadAzrael`, `$afinidadValentino`, `$afinidadMarcos`, `$personajePersonalizado` y `$cocheEstacionado`. La personalización se conserva como marcador narrativo; su minijuego **no está implementado**. `$cocheEstacionado` pasa a `true` al completar Parking Chaos y se guarda. Yarn no debería ejecutar otra vez el minijuego si ya vale `true`.

## Comandos activos y receptores

| Comando | Receptor | Método en C# | Recurso o efecto |
| --- | --- | --- | --- |
| `set_bg` | `ControladordeEscenas` | `ControladorEscenas.SetBackground` | Incluye `Auditorio1/2`, `Cafeteria1/2`, `BanoHombres2`, `Explanada`, `Enfermeria`, `Cuarto` y los fondos previos, todos presentes en `Historia.unity`. |
| `set_bg_visible` | `ControladordeEscenas` | `ControladorEscenas.SetVisible` | Oculta o muestra el fondo al final. |
| `set_sprite` | `ControladordeSprites` | `ControladorSprites.SetSprite` | `ANormal`, `AMolesto`, `AFeliz` en la lista de sprites. |
| `set_sprite_visible` | `ControladordeSprites` | `ControladorSprites.SetVisible` | Muestra a Azrael al entrar y lo oculta al salir. |
| `play_parking_minigame` | Comando local del `DialogueRunner` | `ParkingNarrativeBridge.PlayParkingMinigame`, registrado por `StorySaveBridge` | Carga `Assets/ParkingChaos/Scenes/Gameplay.unity` y espera la victoria. No lleva argumento de receptor. |
| `play_sfx`, `stop_sfx`, `play_music`, `play_ambience`, `stop_ambience` | `ControladordeAudio` | `ControladorAudio` | Fuentes originales para alarma, motor, café, abrigo, persecución, Sunflowers y lluvia. |
| `open_phone` | Comando local del `DialogueRunner` | `StorySaveBridge.OpenPhone` | Teléfono original y mensajes según las tres variables de contacto; final del capítulo y regreso al menú. |
| `wait` | Yarn Spinner | Integrado | Esperas del guion. |

`set_bg_wait`, `set_cutscene`, `set_cutscene_visible`, `anim_trigger`, `anim_bool`, `anim_wait` y `stop_music` están implementados, pero no se ejecutan en el Yarn de producción actual. Los nombres de animaciones escritos tras `//` siguen siendo comentarios. `CinematicaActual` conserva `ID_Azrael` oculto al inicio; no hay una orden activa que lo muestre. Los antiguos marcadores técnicos de personalización y café son comentarios Yarn; no aparecen como diálogo. Falta la ilustración original de la sala en `Capitulo1_Final`, por lo que ese tramo conserva fondo negro hasta `Cuarto`.

## Guardado y límites

`StorySaveBridge.OnNodeEnter` autoguarda el estado al **inicio** de cada nodo. Guardar manualmente escribe ese último checkpoint seguro; al cargar se restauran variables y estado visual, y se vuelve a ejecutar el nodo desde el principio. No hay reanudación por línea. El puente guarda al salir de Parking Chaos hacia `LlegandoAUni` con `$cocheEstacionado=true`. La pantalla nueva de nombre define `$tn` antes de `Start`; un guardado aislado confirmó `María José`. Las siete variantes de Valentino pasaron con variables condicionales verificadas. Quedan pendientes una partida manual completa y una carga con personaje/cinemática visibles.


## Corrección de expresiones vocales — 2 de diciembre de 2026

Se diagnosticó que las voces estaban importadas y conectadas en Historia, pero sus indicaciones eran comentarios del Yarn. Se añadieron 24 órdenes play_sfx con clips originales de T/N, Azrael, Marcos, Paula y Valentino en los momentos identificados. El diálogo y las órdenes previas se compararon con el respaldo y permanecen iguales. El detalle de nodos y clips está en `docs/VOICE_CUES.md` (desde docs: `VOICE_CUES.md`). No se modificaron el controlador de audio, los ajustes del usuario ni los recursos originales.

Validación: siete variantes A–G registraron `TECO_VOICES_PROBE_OK` y el recorrido completo `TECO_CHAPTER_PROBE_ALL_OK` en Play Mode. La comprobación observó clips no vacíos reproduciéndose con volumen positivo y sin mute; no es una escucha de altavoces. La primera prueba comprobaba únicamente al presentar líneas y no alcanzaba a observar el gasp breve anterior a una espera de dos segundos; se amplió a los fotogramas durante la espera y se repitió. El aislamiento de partidas se restauró a False. HUMP2 de T/N sigue pendiente de correspondencia segura; no se usaron voces de otro personaje como sustituto. Los clips de Sofí siguen sin momentos de reproducción inequívocos especificados.

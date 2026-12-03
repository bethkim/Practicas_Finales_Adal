using UnityEngine;

public class README : MonoBehaviour
{
///
/// Esto esta para sibir al git por ahora, pero recurda poner detalles
/// sobre la distribucion del proyecto por ejemplo jsjs
///
/// CONTROLES DEL JUGADOR (Escena Particles, Play Mode)
///   W / A / S / D -> Mover
///   Mouse         -> Mirar alrededor
///   Space         -> Saltar
///   E             -> Encender / apagar la linterna
///   Escape        -> Liberar el cursor
///   Clic izquierdo -> Volver a bloquear el cursor
///
/// DIA / NOCHE (Escena Particles, Play Mode)
///   Clic (con la mira) sobre Six   -> Noche (enciende las point lights)
///   Clic (con la mira) sobre Seven -> Dia (apaga las point lights)
///
/// MUSICA (Escena Particles, Play Mode)
///   Suena musica de fondo que cambia sola entre dia y noche.
///   El cambio se hace con un fundido suave al usar Six / Seven.
///   Asignar las canciones a los AudioSource de DayMusic y LiminalMusic.
///
/// CONTROLES DE PARTICULAS (Escena Particles, Play Mode)
///   F -> Activar / desactivar Fuego
///   C -> Activar / desactivar Chispas
///   N -> Activar / desactivar Niebla (VolumetricFog x4)
///   L -> Activar / desactivar Point Light
///
/// Las teclas se pueden cambiar en el Inspector de cada componente.
}

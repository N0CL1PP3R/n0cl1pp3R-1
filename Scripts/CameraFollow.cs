using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Cible à suivre")]
    public Transform player; // le joueur

    [Header("Paramètres de suivi")]
    public float smoothSpeed = 0.125f; // vitesse de lissage
    public Vector3 offset;             // décalage éventuel

    void LateUpdate()
    {
        if (player == null) return;

        // Position cible de la caméra
        Vector3 targetPosition = new Vector3(
            transform.position.x,               // garde la position X de la caméra
            player.position.y + offset.y,       // suit le joueur en Y
            transform.position.z                // garde la profondeur
        );

        // Lissage du mouvement
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, targetPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
}

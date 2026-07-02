using UnityEngine;

public class ArtifactTrigger : MonoBehaviour
{
    [Tooltip("Nombre del recuerdo asociado a este artefacto (referencia narrativa).")]
    public string memoryName = "Recuerdo sin asignar";

    [Tooltip("Si ya fue activado, no vuelve a dispararse.")]
    private bool activated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (activated) return;

        if (other.CompareTag("Player"))
        {
            activated = true;
            ActivateMemory();
        }
    }

    private void ActivateMemory()
    {
        Debug.Log($"[Artefacto] Lena activó el recuerdo: {memoryName}");

        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            rend.material.color = Color.cyan;
        }
    }
}

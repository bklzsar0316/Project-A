using UnityEngine;

/// <summary>
/// Ziyaretci yururken yurume, dururken bekleme animasyonunu oynatir. Yuruyup yurumedigini PatientWalker'dan okur.
/// Iskeletsiz govdeyi gizler, yerine ayni kisinin iskeletli govdesini gosterir.
/// Listede karsiligi olmayan govde eskisi gibi animasyonsuz gorunur.
/// </summary>
public class VisitorAnimator : MonoBehaviour
{
    private static readonly int Walking = Animator.StringToHash("Yuruyor");

    [SerializeField] private PatientWalker walker;
    [SerializeField] private MeshFilter body;
    [SerializeField] private Animator animator;
    [SerializeField] private SkinnedMeshRenderer riggedBody;
    [SerializeField] private float turnSpeed = 360f;
    [Tooltip("Ayni siradaki iki govde ayni kisidir.")]
    [SerializeField] private Mesh[] bodyMeshes;
    [SerializeField] private Mesh[] riggedMeshes;

    private Quaternion _rotation;

    private void Start()
    {
        int index = System.Array.IndexOf(bodyMeshes, body.sharedMesh);
        if (index < 0 || index >= riggedMeshes.Length)
        {
            animator.gameObject.SetActive(false);
            enabled = false;
            return;
        }

        riggedBody.sharedMesh = riggedMeshes[index];
        body.GetComponent<MeshRenderer>().enabled = false;
        _rotation = transform.rotation;
    }

    private void LateUpdate()
    {
        animator.SetBool(Walking, walker.IsWalking);

        // PatientWalker koselerde aninda doner. Gorunen govdeyi yumusak dondururuz.
        _rotation = Quaternion.RotateTowards(_rotation, transform.rotation, turnSpeed * Time.deltaTime);
        animator.transform.rotation = _rotation;
    }
}

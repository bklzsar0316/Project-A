using System;
using UnityEngine;

/// <summary>
/// Zemin ve duvarlarin eski ve yeni gorunumunu yan yana saklar; ikisi arasinda gecis yapar.
/// Eski mesh ve malzemelere dokunmaz, yalnizca hangisinin kullanilacagini degistirir. Collider'lar degismez.
/// Editorde: ust menu > Semih > Dokular.
/// </summary>
public class SurfaceTextureSwitcher : MonoBehaviour
{
    [Serializable]
    public class Surface
    {
        public MeshFilter filter;
        public MeshRenderer renderer;
        public Mesh oldMesh;
        public Material[] oldMaterials;
        public Mesh newMesh;
        public Material[] newMaterials;
    }

    [SerializeField] private Surface[] surfaces = Array.Empty<Surface>();

    public Surface[] Surfaces
    {
        get => surfaces;
        set => surfaces = value;
    }

    public void Apply(bool useNew)
    {
        foreach (Surface surface in surfaces)
        {
            if (surface.filter == null || surface.renderer == null) continue;
            surface.filter.sharedMesh = useNew ? surface.newMesh : surface.oldMesh;
            surface.renderer.sharedMaterials = useNew ? surface.newMaterials : surface.oldMaterials;
        }
    }
}

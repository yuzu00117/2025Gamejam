using UnityEngine;

public class BoneAfterImage : MonoBehaviour
{
    public Transform rootBone; // 残像を作る対象のボーン（例: キャラのHips）
    public float lifeTime = 0.5f; // 残像の生存時間
    public Material ghostMaterial; // 残像用のマテリアル

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Create()
    {
        GameObject clone = new GameObject("AfterImage");
        clone.transform.position = rootBone.position;
        clone.transform.rotation = rootBone.rotation;

        // ボーン階層を複製
        CloneHierarchy(rootBone, clone.transform);

        Destroy(clone, lifeTime);
    }

    private void CloneHierarchy(Transform src, Transform dst)
    {
        foreach (Transform child in src) {
            if(!child.gameObject.activeSelf) continue;

            GameObject clone = new GameObject(child.name);
            clone.transform.parent = dst;
            clone.transform.localPosition = child.localPosition;
            clone.transform.localRotation = child.localRotation;
            clone.transform.localScale = child.localScale;

            SkinnedMeshRenderer smr = child.GetComponent<SkinnedMeshRenderer>();
            if (smr) {
                MeshRenderer meshRenderer = clone.AddComponent<MeshRenderer>();
                meshRenderer.sharedMaterial = ghostMaterial;

                MeshFilter meshFilter = clone.AddComponent<MeshFilter>();
                Mesh mesh = new Mesh();
                smr.BakeMesh(mesh);
                meshFilter.sharedMesh = mesh;

                clone.AddComponent<AfterImage>();
            }

            // 再帰的に複製
            CloneHierarchy(child, clone.transform);
        }
    }
}

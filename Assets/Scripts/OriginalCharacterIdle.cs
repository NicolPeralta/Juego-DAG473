using UnityEngine;
// Reuses only the menu's gentle base sway. Original meshes remain rigid and keep their faces.
[DefaultExecutionOrder(100)]
public class OriginalCharacterIdle : MonoBehaviour
{
    public Animator animationSource;
    public Transform sourceBone;
    public Quaternion sourceRestRotation = Quaternion.identity;
    public Transform[] originalParts;
    public Vector3 pivot;
    [Range(0,1)] public float phase;
    [Range(0,2)] public float maximumAngle = 1f;
    Vector3[] positions;
    Quaternion[] rotations;
    void Awake()
    {
        positions=new Vector3[originalParts.Length]; rotations=new Quaternion[originalParts.Length];
        for(int i=0;i<originalParts.Length;i++){positions[i]=originalParts[i].localPosition;rotations[i]=originalParts[i].localRotation;}
    }
    void Start()
    {
        animationSource.applyRootMotion=false;
        animationSource.updateMode=AnimatorUpdateMode.Normal;
        animationSource.Play(0,0,phase);
    }
    void LateUpdate()
    {
        if(!sourceBone || Time.timeScale==0) return;
        var delta=sourceBone.localRotation*Quaternion.Inverse(sourceRestRotation);
        delta.ToAngleAxis(out float angle,out Vector3 axis);
        if(angle>180)angle-=360;
        var sway=axis.sqrMagnitude>.001f?Quaternion.AngleAxis(Mathf.Clamp(angle*.45f,-maximumAngle,maximumAngle),axis):Quaternion.identity;
        for(int i=0;i<originalParts.Length;i++)if(originalParts[i]){
            originalParts[i].localPosition=pivot+sway*(positions[i]-pivot);
            originalParts[i].localRotation=sway*rotations[i];
        }
    }
    void OnDisable()
    {
        if(positions==null)return;
        for(int i=0;i<originalParts.Length;i++)if(originalParts[i]){originalParts[i].localPosition=positions[i];originalParts[i].localRotation=rotations[i];}
    }
}

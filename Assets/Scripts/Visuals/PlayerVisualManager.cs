using DG.Tweening;
using UnityEngine;

public class PlayerVisualManager : MonoBehaviour
{
    public Transform scaleParent;
    public Movement movement;

    Tween walk;

    void Start()
    {
        movement.jump += Jump;
        movement.land += Land;
        movement.startWalking += StartWalking;
        movement.stopWalking += StopWalking;
    }

    void Jump()
    {
        scaleParent.localScale = Vector3.one;
        scaleParent.DOPunchScale(new Vector3(-0.1f, .1f), 0.3f, 2, 1).OnComplete(() => scaleParent.DOScale(Vector3.one, .1f));
    }

    void Land()
    {
        scaleParent.localScale = Vector3.one;
        scaleParent.DOPunchScale(new Vector3(.1f, -.1f), 0.3f, 2, 1).OnComplete(() => scaleParent.DOScale(Vector3.one, .1f));
    }

    void StartWalking()
    {
        walk = scaleParent.DOPunchScale(new Vector3(.1f, -.08f), .4f, 2, .5f).SetLoops(-1).OnComplete(() => scaleParent.DOScale(Vector3.one, .05f));
    }

    void StopWalking()
    {
        walk.Kill();
        scaleParent.DOScale(Vector3.one, .05f);
    }
}

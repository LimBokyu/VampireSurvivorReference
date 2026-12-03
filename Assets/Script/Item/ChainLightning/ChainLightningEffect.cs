
using System.Collections;
using UnityEngine;

public class ChainLightningEffect : MonoBehaviour
{
    [SerializeField]
    private LineRenderer lightningLine;
    [SerializeField]
    private ParticleSystem impactParticle;

    private const int pointCount = 5;

    public void Play(Vector3 startPos, Vector3 endPos)
    {
        lightningLine.positionCount = pointCount;

        Vector3 direction = (endPos - startPos).normalized;

        Vector3 side = Vector3.Cross(direction, Vector3.up).normalized;

        if (side == Vector3.zero)
            side = Vector3.Cross(direction, Vector3.right).normalized;

        Vector3 up = Vector3.Cross(direction, side).normalized;

        lightningLine.SetPosition(0, startPos);

        for (int i = 1; i < pointCount - 1; i++)
        {
            float t = (float)i / (pointCount - 1);

            Vector3 point = Vector3.Lerp(startPos, endPos, t);

            point += side * Random.Range(-0.2f, 0.2f);
            point += up * Random.Range(-0.2f, 0.2f);

            lightningLine.SetPosition(i, point);
        }

        lightningLine.SetPosition(pointCount - 1, endPos);

        impactParticle.transform.position = endPos;
        impactParticle.Play();

        Destroy(gameObject, 0.3f);
    }
}

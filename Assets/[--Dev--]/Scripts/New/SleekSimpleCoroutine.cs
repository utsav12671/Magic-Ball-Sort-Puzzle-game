using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SleekSimpleCoroutine : MonoBehaviour
{
    public bool Sleek_IsMineGameObject { get; private set; }

    public bool Sleek_AutoDestruct { get; set; }

    public void Sleek_StopCoroutineManually()
    {
        StopAllCoroutines();
        Sleek_FinishAndDestroy();
    }

    private void Sleek_FinishAndDestroy(Action onFinished = null)
    {
        onFinished?.Invoke();
        if (!Sleek_AutoDestruct)
            return;
        if (Sleek_IsMineGameObject)
            DestroyImmediate(gameObject);
        else
        {
            DestroyImmediate(this);
        }
    }


    public void Sleek_CallCoroutineForEveryFrame(Func<bool> terminateFunc, Action frameFunction, Action onFinished = null)
    {
        StartCoroutine(Sleek_CallCoroutineForEveryFrameEnumerator(terminateFunc, frameFunction, () =>
        {
            Sleek_FinishAndDestroy(onFinished);
        }));
    }

    public static IEnumerator Sleek_CallCoroutineForEveryFrameEnumerator(Func<bool> terminateFunc, Action frameFunction, Action onFinished = null)
    {
        if (terminateFunc == null)
            throw new Exception("Terminate Action important to Call this Coroutine");

        while (!terminateFunc())
        {
            frameFunction?.Invoke();
            yield return null;
        }

        onFinished?.Invoke();
    }


    public void SleekDelay(float delay, Action onFinished = null)
    {
        StartCoroutine(Sleek_DelayEnumerator(delay, () =>
        {
            Sleek_FinishAndDestroy(onFinished);
        }));
    }

    public void SleekWaitUntil(Func<bool> condition, Action action)
    {
        StartCoroutine(Sleek_WaitUntilEnumerator(condition, () => { Sleek_FinishAndDestroy(action); }));
    }

    public static IEnumerator Sleek_WaitUntilEnumerator(Func<bool> condition, Action completed = null)
    {
        while (!condition())
        {
            yield return null;
        }
        completed?.Invoke();
    }

    public static IEnumerator Sleek_DelayEnumerator(float delay, Action onFinished = null)
    {
        yield return new WaitForSeconds(delay);
        onFinished?.Invoke();
    }

    public void Sleek_LerpNormalized(Action<float> onCallOnFrame, Action onFinished = null,
                               float lerpSpeed = 1f, float startNormalized = 0f,
                               float targetNormalized = 1.1f)
    {
        StartCoroutine(Sleek_LerpNormalizedEnumerator(onCallOnFrame, () =>
        {
            Sleek_FinishAndDestroy(onFinished);
        }, lerpSpeed, startNormalized, targetNormalized));
    }

    public static IEnumerator Sleek_LerpNormalizedEnumerator(Action<float> onCallOnFrame, Action onFinished = null,
                                  float lerpSpeed = 1f, float startNormalized = 0f, float targetNormalized = 1.1f)
    {
        var currentNormalized = startNormalized;
        while (true)
        {
            currentNormalized = Mathf.Lerp(currentNormalized, targetNormalized, lerpSpeed * Time.deltaTime);

            if (currentNormalized >= 1)
            {
                currentNormalized = 1f;
                onCallOnFrame?.Invoke(currentNormalized);
                break;
            }
            
            
            onCallOnFrame?.Invoke(currentNormalized);
            yield return null;
        }

        onFinished?.Invoke();

    }


    public void Sleek_Coroutine(IEnumerator coroutine, Action completed = null)
    {
        StartCoroutine(Sleek_CoroutineEnumerator(coroutine, () => Sleek_FinishAndDestroy(completed)));
    }

    public static IEnumerator Sleek_CoroutineEnumerator(IEnumerator coroutine, Action completed = null)
    {
        yield return coroutine;
        completed?.Invoke();
    }

    public static IEnumerator Sleek_MergeSequence(IEnumerable<IEnumerator> coroutines, Action completed = null, float delayBetween = 0f)
    {
        var list = coroutines.ToList();
        foreach (var enumerator in list)
        {
            yield return enumerator;
            if (delayBetween > 0)
                yield return new WaitForSeconds(delayBetween);
        }
        completed?.Invoke();
    }

    public void Sleek_MoveTowards(Quaternion start, Quaternion end, Action<Quaternion> onFrame, Action onFinished = null,
        float normalizedSpeed = 1)
    {
        Sleek_MoveTowards(0, 1, (n) =>
        {
            onFrame?.Invoke(Quaternion.Lerp(start, end, n));
        }, onFinished, normalizedSpeed);
    }

    public void Sleek_MoveTowards(Vector3 start, Vector3 end, Action<Vector3> onFrame, Action onFinished = null,
        float speed = 1)
    {
        Sleek_MoveTowards(0, 1, (n) =>
        {
            onFrame?.Invoke(Vector3.Lerp(start, end, n));
        }, onFinished, speed / (end - start).magnitude);
    }

    public void Sleek_MoveTowards(float start = 0f, float end = 1f, Action<float> onCallOnFrame = null, Action onFinished = null,
        float speed = 1f)
    {
        Sleek_MoveTowards(start, end, onCallOnFrame, () =>
        {
            Sleek_FinishAndDestroy(onFinished);
        }, (n) => speed);
    }


    public void Sleek_MoveTowards(float start = 0f, float end = 1f, Action<float> onCallOnFrame = null, Action onFinished = null,
        Func<float, float> speed = null)
    {
        StartCoroutine(Sleek_MoveTowardsEnumerator(start, end, onCallOnFrame, () =>
        {
            Sleek_FinishAndDestroy(onFinished);
        }, speed));
    }

    public void Sleek_MoveTowardsAngle(float start = 0f, float end = 1f, Action<float> onCallOnFrame = null, Action onFinished = null,
        float speed = 1f)
    {
        StartCoroutine(Sleek_MoveTowardsAngleEnumerator(start, end, onCallOnFrame, () =>
        {
            Sleek_FinishAndDestroy(onFinished);
        }, speed));
    }

    public static IEnumerator Sleek_MoveTowardsEnumerator(float start = 0f, float end = 1f,
        Action<float> onCallOnFrame = null, Action onFinished = null,
        float speed = 1)
    {
        yield return Sleek_MoveTowardsEnumerator(start, end, onCallOnFrame, onFinished, (n) => speed);
    }

    public static IEnumerator Sleek_MoveTowardsEnumerator(float start = 0f, float end = 1f, Action<float> onCallOnFrame = null, Action onFinished = null,
                                   Func<float, float> speed = null)
    {
        speed = speed ?? (f => 1f);
        if (Math.Abs(start - end) < float.Epsilon)
        {
            onFinished?.Invoke();
            yield break;
        }

        var currentNormalized = start;
        while (true)
        {
            currentNormalized = Mathf.MoveTowards(currentNormalized, end, speed(currentNormalized) * Time.deltaTime);

            if (start < end && currentNormalized >= end || start > end && currentNormalized <= end)
            {

                currentNormalized = end;
                onCallOnFrame?.Invoke(currentNormalized);
                break;
            }

            onCallOnFrame?.Invoke(currentNormalized);
            yield return null;
        }

        onFinished?.Invoke();

    }

    public static IEnumerator Sleek_MoveTowardsAngleEnumerator(float start = 0f, float end = 1f, Action<float> onCallOnFrame = null, Action onFinished = null,
                                   float speed = 1f)
    {
        if (Math.Abs(start - end) < float.Epsilon)
        {
            onFinished?.Invoke();
            yield break;
        }

        var currentNormalized = start;
        while (true)
        {
            currentNormalized = Mathf.MoveTowardsAngle(currentNormalized, end, speed * Time.deltaTime);

            if (start < end && currentNormalized >= end || start > end && currentNormalized <= end)
            {

                currentNormalized = end;
                onCallOnFrame?.Invoke(currentNormalized);
                break;
            }

            onCallOnFrame?.Invoke(currentNormalized);
            yield return null;
        }

        onFinished?.Invoke();

    }

    public static SleekSimpleCoroutine Sleek_Create(GameObject go = null, bool autoDestruct = true)
    {

        SleekSimpleCoroutine simpleCoroutine;

        if (!go)
        {
            go = new GameObject("SimpleCoroutine");
            simpleCoroutine = go.AddComponent<SleekSimpleCoroutine>();
            simpleCoroutine.Sleek_IsMineGameObject = true;
        }
        else
        {
            simpleCoroutine = go.AddComponent<SleekSimpleCoroutine>();
        }
        simpleCoroutine.Sleek_AutoDestruct = autoDestruct;

        return simpleCoroutine;
    }
}

//public class Path
//{
//    public static Vector2 Lerb(IEnumerable<Vector3> points, float t)
//    {
//        var list = points.ToList();
//        var totalLength = 0f;
//        for (var i = 0; i < list.Count-1; i++)
//        {
//            totalLength += (list[i + 1] - list[i]).magnitude;
//        }
//
//        var length = Mathf.Lerp(0,totalLength,t);
//
//        if (length <= 0)
//            return list.First();
//
//        if (length >= totalLength)
//            return list.Last();
//        var elapsedLength = 0f;
//        for (var i = 0; i < list.Count-1; i++)
//        {
//            var currentLength = elapsedLength + (list[i + 1] - list[i]).magnitude;
//
//            if (length <= currentLength)
//            {
//                return Vector3.Lerp(list[i], list[i + 1], (length - elapsedLength) / (currentLength - elapsedLength));
//            }
//        }
//
//        return list.Last();
//    }
//}
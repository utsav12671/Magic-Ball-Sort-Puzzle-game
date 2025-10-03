using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using UnityEngine;

public class SleekHolder : MonoBehaviour, Sleek_IInitializable<IEnumerable<SleekBall>>
{
    [SerializeField] private int Sleek_Max_Balls;
    [SerializeField] private float Sleek_Ball_Radius;

    [SerializeField] private AudioClip Sleek_popClip, Sleek_putClip;

    [SerializeField]public List<SleekBall> Sleek_balls = new List<SleekBall>();
    private bool Sleek_isPending;

    public bool IsFull => Sleek_balls.Count >= Sleek_Max_Balls;
    public SleekBall Sleek_TopBall => Sleek_balls.LastOrDefault();
    public IEnumerable<SleekBall> Sleek_Balls => Sleek_balls;

    public ParticleSystem WinEffect;

    void OnEnable()
    {
        StaticData.WinEffect += Playpartical;
    }

    void OnDisable()
    {
        StaticData.WinEffect -= Playpartical;
    }

    void Playpartical()
    {
        WinEffect.Play();
    }
    public bool Sleek_Is_Pending
    {
        get => Sleek_isPending;
        set
        {
            if (Sleek_isPending == value)
                return;
            if (Sleek_balls.Count == 0)
            {
                Sleek_isPending = false;
                return;
            }

            if (value)
            {
                Sleek_PendingBall = Sleek_balls.Last();
                Sleek_PendingBall.Move(Sleek_PendingPoint);
                Sleek_PlayClipIfCan(Sleek_popClip);
            }
            else if (Sleek_PendingBall != null)
            {
                Sleek_PendingBall.Move(Sleek_GetBallPosition(Sleek_balls.Count - 1));
                Sleek_PendingBall = null;
                Sleek_PlayClipIfCan(Sleek_popClip);
            }

            Sleek_isPending = value;
        }
    }
    public bool Sleek_Initialized { get; private set; }
    public SleekBall Sleek_PendingBall { get; private set; }
    public Vector2 Sleek_PendingPoint => Sleek_GetBallPosition(Sleek_Max_Balls) + 0.5f * Vector2.up;

    public SleekBall Sleek_RemoveTopBall()
    {
        if (Sleek_balls.Count == 0)
            throw new InvalidOperationException();

    

        var ball = Sleek_balls.Last();
        Sleek_balls.Remove(ball);
        Sleek_PendingBall = null;
        Sleek_Is_Pending = false;
        return ball;
    }

    public void Sleek_Move(SleekBall ball)
    {
        if (Sleek_Is_Pending)
        {
            Sleek_Is_Pending = false;
        }
        Sleek_PlayClipIfCan(Sleek_putClip);
        Sleek_balls.Add(ball);
        ball.Move(Sleek_PendingPoint + Vector2.up * 0.1f, Sleek_GetBallPosition(Sleek_balls.Count - 1));
    }


    public Vector2 Sleek_GetBallPosition(int index)
    {
        return transform.TransformPoint((index + 0.5f) * 2 * Sleek_Ball_Radius * Vector2.up);
    }

    private void Sleek_PlayClipIfCan(AudioClip clip, float volume = 0.35f)
    {
        if (!SleekAudioManager.IsSleekSoundEnabled || clip == null)
            return;
        AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
    }

    public void Sleek_Init(IEnumerable<SleekBall> balls)
    {
        var list = balls.ToList();
        if (Sleek_Initialized)
            return;
        Sleek_balls.AddRange(list);
        for (var i = 0; i < Sleek_balls.Count; i++)
        {
            Sleek_balls[i].transform.position = Sleek_GetBallPosition(i);
        }
        Sleek_Initialized = true;
    }
}
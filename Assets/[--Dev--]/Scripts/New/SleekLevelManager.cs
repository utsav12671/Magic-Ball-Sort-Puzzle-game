using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SleekLevelManager : MonoBehaviour
{
    public static SleekLevelManager Instance { get; private set; }
    public static event Action SleekLevelCompleted;

    [SerializeField] private float _minXDistanceBetweenHolders;
    [SerializeField] private Camera _camera;
    [SerializeField] private Holder _holderPrefab;
    [SerializeField] private SleekBall _ballPrefab;

    [SerializeField] private AudioClip Sleek_winClip;

    public GameMode GameMode { get; private set; } = GameMode.Easy;
    public LevelType Level { get; private set; }

    private readonly List<Holder> Sleek_holders = new List<Holder>();

    private readonly Stack<SleekMoveData> Sleek_undoStack = new Stack<SleekMoveData>();

    public State CurrentState { get; private set; } = State.None;

    public bool HaveUndo => Sleek_undoStack.Count > 0;

    private void Awake()
    {
        Instance = this;
        var loadGameData = SleekGameManager.SleekLoadGameData;
        GameMode = loadGameData.SleekGameMode;
        Level = loadGameData.SleekLevel;
        SleekLoadLevel();
        CurrentState = State.Playing;
    }

    private void SleekLoadLevel()
    {
        var list = SleekPositionsForHolders(Level.Level.Count, out var width).ToList();
        _camera.orthographicSize = 0.5f * width * Screen.height / Screen.width;

        for (var i = 0; i < Level.Level.Count; i++)
        {
            var levelColumn = Level.Level[i];
            var holder = Instantiate(_holderPrefab, list[i], Quaternion.identity);

            holder.Init(levelColumn.Select(g =>
            {
                var ball = Instantiate(_ballPrefab);
                ball.GroupId = g;
                return ball;
            }));

            Sleek_holders.Add(holder);
        }
    }

    public void SleekOnClickUndo()
    {
        if(CurrentState!=State.Playing || Sleek_undoStack.Count<=0)
            return;

        var moveData = Sleek_undoStack.Pop();
        MoveBallFromOneToAnother(moveData.SleekToHolder,moveData.SleekFromHolder);
    }

    private void Update()
    {

        if(CurrentState != State.Playing)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            var collider = Physics2D.OverlapPoint(_camera.ScreenToWorldPoint(Input.mousePosition));
            if (collider != null)
            {
                var holder = collider.GetComponent<Holder>();

                if (holder != null)
                    SleekOnClickHolder(holder);
            }
        }
    }

    private void SleekOnClickHolder(Holder holder)
    {
        var pendingHolder = Sleek_holders.FirstOrDefault(h => h.IsPending);

        if (pendingHolder != null && pendingHolder != holder)
        {
            if (holder.TopBall == null || (pendingHolder.TopBall.GroupId == holder.TopBall.GroupId && !holder.IsFull))
            {
                Sleek_undoStack.Push(new SleekMoveData
                {
                    SleekFromHolder = pendingHolder,
                    SleekToHolder = holder,
                    SleekBall = pendingHolder.TopBall
                });
                MoveBallFromOneToAnother(pendingHolder,holder);

            }
            else
            {
                pendingHolder.IsPending = false;
                holder.IsPending = true;
            }
        }
        else
        {
            if (holder.Balls.Any())
                holder.IsPending = !holder.IsPending;
        }
    }

    private void MoveBallFromOneToAnother(Holder fromHolder,Holder toHolder)
    {
        toHolder.Move(fromHolder.RemoveTopBall());
        SleekCheckAndGameOver();
    }

    private void SleekCheckAndGameOver()
    {
        if (Sleek_holders.All(holder =>
        {
            var balls = holder.Balls.ToList();
            return balls.Count == 0 || balls.All(ball => ball.GroupId == balls.First().GroupId);
        }) && Sleek_holders.Where(holder => holder.Balls.Any()).GroupBy(holder => holder.Balls.First().GroupId).All(holders => holders.Count()==1)) 
        {
            SleekOverTheGame();
        }
    }

    private void SleekOverTheGame()
    {
        if(CurrentState!=State.Playing)
            return;

        SleekPlayClipIfCan(Sleek_winClip);
        CurrentState = State.Over;

        SleekResourceManager.CompleteLevel(GameMode,Level.Number);
        SleekLevelCompleted?.Invoke();
    }

    private void SleekPlayClipIfCan(AudioClip clip,float volume=0.35f)
    {
        if(!SleekAudioManager.IsSleekSoundEnabled || clip ==null)
            return;
        AudioSource.PlayClipAtPoint(clip,Camera.main.transform.position,volume);
    }

    public IEnumerable<Vector2> SleekPositionsForHolders(int count, out float expectWidth)
    {
        expectWidth = 4 * _minXDistanceBetweenHolders;
        if (count <= 6)
        {
            var minPoint = transform.position - ((count - 1) / 2f) * _minXDistanceBetweenHolders * Vector3.right - Vector3.up*1f;

            expectWidth = Mathf.Max(count * _minXDistanceBetweenHolders, expectWidth);

            return Enumerable.Range(0, count)
                .Select(i => (Vector2) minPoint + i * _minXDistanceBetweenHolders * Vector2.right);
        }

        var aspect = (float) Screen.width / Screen.height;

        var maxCountInRow = Mathf.CeilToInt(count / 2f);

        if ((maxCountInRow + 1) * _minXDistanceBetweenHolders > expectWidth)
        {
            expectWidth = (maxCountInRow + 1) * _minXDistanceBetweenHolders;
        }

        var height = expectWidth / aspect;


        var list = new List<Vector2>();
        var topRowMinPoint = transform.position + Vector3.up * height / 6f -
                             ((maxCountInRow - 1) / 2f) * _minXDistanceBetweenHolders * Vector3.right - Vector3.up*1f;
        list.AddRange(Enumerable.Range(0, maxCountInRow)
            .Select(i => (Vector2) topRowMinPoint + i * _minXDistanceBetweenHolders * Vector2.right));

        var lowRowMinPoint = transform.position - Vector3.up * height / 6f -
                             (((count - maxCountInRow) - 1) / 2f) * _minXDistanceBetweenHolders * Vector3.right - Vector3.up * 1f;
        list.AddRange(Enumerable.Range(0, count - maxCountInRow)
            .Select(i => (Vector2) lowRowMinPoint + i * _minXDistanceBetweenHolders * Vector2.right));

        return list;
    }


    public enum State
    {
        None,Playing,Over
    }

    public struct SleekMoveData
    {
        public Holder SleekFromHolder { get; set; }
        public Holder SleekToHolder { get; set; }
        public SleekBall SleekBall { get; set; }
    }
}

[Serializable]
public struct SleekLevelGroup:IEnumerable<LevelType>
{
    public List<LevelType> LevelType;
    public IEnumerator<LevelType> GetEnumerator()
    {
        return LevelType?.GetEnumerator() ?? Enumerable.Empty<LevelType>().GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

[Serializable]
public struct LevelType
{
    public int Number;
    public List<SleekLevelColumn> Level;
}

[Serializable]
public struct SleekLevelColumn : IEnumerable<int>
{
    public List<int> values;

    public IEnumerator<int> GetEnumerator()
    {
        return values?.GetEnumerator() ?? Enumerable.Empty<int>().GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
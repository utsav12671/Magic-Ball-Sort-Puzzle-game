using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class SleekLevelManager : MonoBehaviour
{
    public static SleekLevelManager Instance { get; private set; }
    public static event Action SleekLevelCompleted;

    [SerializeField] private float _minXDistanceBetweenHolders;
    [SerializeField] private Camera _camera;
    [SerializeField] private SleekHolder _holderPrefab;
    [SerializeField] private SleekBall _ballPrefab;

    [SerializeField] private AudioClip Sleek_winClip;

    public GameMode GameMode { get; private set; } = GameMode.Easy;
    public LevelType Level { get; private set; }

    private readonly List<SleekHolder> Sleek_holders = new List<SleekHolder>();

    private readonly Stack<SleekMoveData> Sleek_undoStack = new Stack<SleekMoveData>();

    public State CurrentState { get; private set; } = State.None;

    public bool HaveUndo => Sleek_undoStack.Count > 0;

 public float minSizeMultiplier = 7f;  // how much you allow it to zoom in
    public float maxSizeMultiplier = 9f; 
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
        // _camera.orthographicSize = .6f * width * Screen.height / Screen.width;

         float screenRatio = (float)Screen.width / (float)Screen.height;
        float size = width / (2f * screenRatio);

        size = Mathf.Clamp(size, minSizeMultiplier, maxSizeMultiplier);
        _camera.orthographicSize = size;

        for (var i = 0; i < Level.Level.Count; i++)
        {
            var levelColumn = Level.Level[i];
            var holder = Instantiate(_holderPrefab, list[i], Quaternion.identity);

            holder.Sleek_Init(levelColumn.Select(g =>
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
        if (CurrentState != State.Playing || Sleek_undoStack.Count <= 0)
            return;

        var moveData = Sleek_undoStack.Pop();
        MoveBallFromOneToAnother(moveData.SleekToHolder, moveData.SleekFromHolder);
    }

    private void Update()
    {

        if (CurrentState != State.Playing)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            var collider = Physics2D.OverlapPoint(_camera.ScreenToWorldPoint(Input.mousePosition));
            if (collider != null)
            {
                var holder = collider.GetComponent<SleekHolder>();

                if (holder != null)
                    SleekOnClickHolder(holder);
            }
        }
    }

    private void SleekOnClickHolder(SleekHolder holder)
    {
        var pendingHolder = Sleek_holders.FirstOrDefault(h => h.Sleek_Is_Pending);

        if (pendingHolder != null && pendingHolder != holder)
        {
            if (holder.Sleek_TopBall == null || (pendingHolder.Sleek_TopBall.GroupId == holder.Sleek_TopBall.GroupId && !holder.IsFull))
            {
                Sleek_undoStack.Push(new SleekMoveData
                {
                    SleekFromHolder = pendingHolder,
                    SleekToHolder = holder,
                    SleekBall = pendingHolder.Sleek_TopBall
                });
                MoveBallFromOneToAnother(pendingHolder, holder);

            }
            else
            {
                pendingHolder.Sleek_Is_Pending = false;
                holder.Sleek_Is_Pending = true;
            }
        }
        else
        {
            if (holder.Sleek_Balls.Any())
                holder.Sleek_Is_Pending = !holder.Sleek_Is_Pending;
        }
    }

    private void MoveBallFromOneToAnother(SleekHolder fromHolder, SleekHolder toHolder)
    {
        toHolder.Sleek_Move(fromHolder.Sleek_RemoveTopBall());
        SleekCheckAndGameOver();
    }

    private void SleekCheckAndGameOver()
    {
        if (Sleek_holders.All(holder =>
        {
            var balls = holder.Sleek_Balls.ToList();
            return balls.Count == 0 || balls.All(ball => ball.GroupId == balls.First().GroupId);
        }) && Sleek_holders.Where(holder => holder.Sleek_Balls.Any()).GroupBy(holder => holder.Sleek_Balls.First().GroupId).All(holders => holders.Count() == 1))
        {
            foreach (SleekHolder item in Sleek_holders)
            {
                if (item.Sleek_balls.Count != 0)
                {
                    item.WinEffect.Play();
                }
            } 
            SleekOverTheGame();
        }
    }

    private void SleekOverTheGame()
    {
        if (CurrentState != State.Playing)
            return;

        SleekPlayClipIfCan(Sleek_winClip);
        CurrentState = State.Over;

        SleekResourceManager.CompleteLevel(GameMode, Level.Number);
        SleekLevelCompleted?.Invoke();
    }

    private void SleekPlayClipIfCan(AudioClip clip, float volume = 0.35f)
    {
        if (!SleekAudioManager.IsSleekSoundEnabled || clip == null)
            return;
        AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
    }

    public IEnumerable<Vector2> SleekPositionsForHolders(int count, out float expectWidth)
    {
        expectWidth = 4 * _minXDistanceBetweenHolders;
        if (count <= 6)
        {
            var minPoint = transform.position - ((count - 1) / 2f) * _minXDistanceBetweenHolders * Vector3.right - Vector3.up * 1f;

            expectWidth = Mathf.Max(count * _minXDistanceBetweenHolders, expectWidth);

            return Enumerable.Range(0, count)
                .Select(i => (Vector2)minPoint + i * _minXDistanceBetweenHolders * Vector2.right);
        }

        var aspect = (float)Screen.width / Screen.height;

        var maxCountInRow = Mathf.CeilToInt(count / 2f);

        if ((maxCountInRow + 1) * _minXDistanceBetweenHolders > expectWidth)
        {
            expectWidth = (maxCountInRow + 1) * _minXDistanceBetweenHolders;
        }

        var height = expectWidth / aspect;


        var list = new List<Vector2>();
        var topRowMinPoint = transform.position + Vector3.up * height / 6f -
                             ((maxCountInRow - 1) / 2f) * _minXDistanceBetweenHolders * Vector3.right - Vector3.up * 1f;
        list.AddRange(Enumerable.Range(0, maxCountInRow)
            .Select(i => (Vector2)topRowMinPoint + i * _minXDistanceBetweenHolders * Vector2.right));

        var lowRowMinPoint = transform.position - Vector3.up * height / 6f -
                             (((count - maxCountInRow) - 1) / 2f) * _minXDistanceBetweenHolders * Vector3.right - Vector3.up * 1f;
        list.AddRange(Enumerable.Range(0, count - maxCountInRow)
            .Select(i => (Vector2)lowRowMinPoint + i * _minXDistanceBetweenHolders * Vector2.right));

        return list;
    }


    public enum State
    {
        None, Playing, Over
    }

    public struct SleekMoveData
    {
        public SleekHolder SleekFromHolder { get; set; }
        public SleekHolder SleekToHolder { get; set; }
        public SleekBall SleekBall { get; set; }
    }
}

[Serializable]
public struct SleekLevelGroup : IEnumerable<LevelType>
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
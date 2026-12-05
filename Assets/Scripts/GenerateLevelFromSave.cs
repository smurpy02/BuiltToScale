using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GenerateLevelFromSave : MonoBehaviour
{
    public Player player;
    public Pattern pattern;
    public CameraMovementControl camControl;

    public List<GridEditable> grids;

    public ListOfComponentReferences components;

    public static LevelData levelData;

    protected virtual void Start()
    {
        GenerateLevel();
    }

    public void GenerateLevel()
    {
        if (levelData == null)
        {
            Debug.LogError("LevelData is Null. Grabbing Default");
            LoadLevelOne();
            if (levelData == null) return;
        }

        GenerateGrid();
        GeneratePlayer();
        GeneratePattern();
        GeneratePuzzleComponents();
    }

    void LoadLevelOne()
    {
        var holder = LevelMemoryManager.GetChapterLevelHolder();

        if (holder.IsUnityNull()) return; if (holder.chapters.IsUnityNull()) return; if (holder.chapters.Count == 0) return;

        var chapter1 = holder.chapters[0];

        if (chapter1.IsUnityNull()) return; if (chapter1.levels.IsUnityNull()) return; if (chapter1.levels.Count == 0) return;

        var level1 = chapter1.levels[0];

        if (level1.IsUnityNull()) return;

        levelData = LevelMemoryManager.GetLevelData(level1.json);
        LevelLoader.currentChapter = chapter1;
        LevelLoader.currentLevel = level1;
    }

    void GenerateGrid()
    {
        grids.ForEach(grid => ConfigureGrid(grid));
    }

    void ConfigureGrid(GridEditable grid)
    {
        foreach (Vector3Int position in levelData.addedTiles)
        {
            grid.PlaceTile(position);
        }

        foreach (Vector3Int position in levelData.removedTiles)
        {
            grid.RemoveTile(position);
        }
    }

    void GeneratePlayer()
    {
        ConfigureExpansionEngine(player.transform, levelData.playerPosition, levelData.playerSquares, player.engine);
    }

    void GeneratePattern()
    {
        ConfigureExpansionEngine(pattern.transform, levelData.patternPosition, levelData.patternSquares, pattern.engine);
    }

    void GeneratePuzzleComponents()
    {
        foreach (var component in levelData.puzzleComponents)
        {
            var prefab = GetPrefabFromID(component.id);

            if (prefab.IsUnityNull())
            {
                Debug.LogWarning($"Puzzle Component with ID {component.id} cannot be found or is null");
                return;
            }

            var componentObject = Instantiate(prefab, component.position, Quaternion.identity);

            OnComponentSpawned(component, componentObject);

            if (component is CloneComponentData) GenerateClone(componentObject, component as CloneComponentData);
            if (component is TextComponentData) GenerateText(componentObject, component as TextComponentData);
            if (component is SnakeComponentData) GenerateSnake(componentObject, component as SnakeComponentData);
            if (component is MidasComponentData) GenerateMidas(component as MidasComponentData);
        }
    }

    protected virtual void OnComponentSpawned(PuzzleComponentData component, GameObject componenetObject) { }

    GameObject GetPrefabFromID(int id)
    {
        foreach (var prefab in components.components) if (prefab.id == id) return GetPrefabFromReference(prefab);

        return null;
    }

    protected virtual GameObject GetPrefabFromReference(PuzzleComponentPrefabReference prefab) => prefab.prefab;

    public void GoToEditor()
    {
        SceneManager.LoadScene("LevelEditor");
    }

    void ConfigureExpansionEngine(Transform target, Vector3 position, List<Vector2Int> squares, ExpansionEngine engine)
    {
        target.position = position;

        squares.ForEach(squarePosition => engine.SpawnBlockPlayer(squarePosition, Vector2Int.zero));
    }

    #region Custom Generation
    void GenerateClone(GameObject cloneInstance, CloneComponentData data)
    {
        var matcher = cloneInstance.GetComponent<PatternMatcher>();

        if (matcher == null)
        {
            Debug.LogWarning("Couldn't find Clone's pattern matcher");
            return;
        }

        camControl.AddComponent(matcher.player.pivot.transform);

        ConfigureExpansionEngine(matcher.player.transform, data.clonePosition, data.cloneSquares, matcher.player.engine);
        ConfigureExpansionEngine(matcher.pattern.transform, data.clonePatternPosition, data.clonePatternSquares, matcher.pattern.engine);
    }

    void GenerateText(GameObject textInstance, TextComponentData textComponentData)
    {
        var text = textInstance.GetComponentInChildren<TextMeshProUGUI>();

        if (text == null)
        {
            Debug.LogWarning("Couldn't find Text Component");
            return;
        }

        text.text = textComponentData.text;
    }

    void GenerateSnake(GameObject snakeInstance, SnakeComponentData snakeComponentData)
    {
        var petrification = snakeInstance.GetComponent<Petrification>();

        if (petrification == null)
        {
            Debug.LogWarning("Couldn't find Petrification Component");
            return;
        }

        petrification.Initiate(player, snakeComponentData.countdown, camControl.transform);
    }

    void GenerateMidas(MidasComponentData componentData)
    {
        foreach (Transform block in pattern.body)
        {
            if (componentData.goldBlocks.Contains(Vector2Int.RoundToInt(block.localPosition)))
            {
                var patternSquare = block.GetComponent<PatternSquare>();

                if (patternSquare == null) continue;

                patternSquare.Gold();
            }
        }
    }
    #endregion
}
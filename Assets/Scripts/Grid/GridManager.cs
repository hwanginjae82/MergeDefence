using UnityEngine;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    [Header("Grid Settings")]
    [SerializeField] private int rows = 4;
    [SerializeField] private int cols = 4;
    [SerializeField] private float cellSize = 1.8f;
    [SerializeField] private float cellSpacing = 0f;
    [SerializeField] private float bottomGap = 0.2f;
    [SerializeField] private GameObject cellPrefab;

    private GridCell[,] grid;
    private Camera mainCam;

    void Awake()
    {
        Instance = this;
        Application.runInBackground = true;
        mainCam = Camera.main;
        BuildGrid();
    }

    void BuildGrid()
    {
        grid = new GridCell[rows, cols];

        float step = cellSize + cellSpacing;
        float totalWidth = cols * cellSize + (cols - 1) * cellSpacing;
        float totalHeight = rows * cellSize + (rows - 1) * cellSpacing;

        float screenBottomZ = mainCam.transform.position.z - mainCam.orthographicSize;
        float screenLeftX = mainCam.transform.position.x - mainCam.orthographicSize * mainCam.aspect;

        float originX = mainCam.transform.position.x - totalWidth / 2f;
        float originZ = screenBottomZ + bottomGap;
        GridTopZ = originZ + totalHeight;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                float x = originX + c * step + cellSize / 2f;
                float z = originZ + r * step + cellSize / 2f;
                Vector3 pos = new Vector3(x, 0f, z);

                GameObject go = Instantiate(cellPrefab, pos, Quaternion.identity, transform);
                go.name = $"Cell_{r}_{c}";
                float visualSize = cellSize * 0.95f;
                go.transform.localScale = new Vector3(visualSize, 0.05f, visualSize);

                GridCell cell = go.GetComponent<GridCell>();
                cell.Init(r, c);
                grid[r, c] = cell;
            }
        }
    }

    public GridCell GetCell(int row, int col)
    {
        if (row < 0 || row >= rows || col < 0 || col >= cols) return null;
        return grid[row, col];
    }

    public GridCell GetEmptyCell()
    {
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                if (!grid[r, c].IsOccupied) return grid[r, c];
        return null;
    }

    public GridCell GetNearestCell(Vector3 worldPos)
    {
        GridCell nearest = null;
        float threshold = (cellSize / 2f) + 0.1f;
        float minDist = threshold;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                float dist = Vector3.Distance(
                    new Vector3(worldPos.x, 0, worldPos.z),
                    new Vector3(grid[r, c].transform.position.x, 0, grid[r, c].transform.position.z));
                if (dist < minDist)
                {
                    minDist = dist;
                    nearest = grid[r, c];
                }
            }
        }
        return nearest;
    }

    public float GridTopZ { get; private set; }

    public bool IsFull()
    {
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                if (!grid[r, c].IsOccupied) return false;
        return true;
    }
}

namespace MazeGenerator;

public class MazeSettings
{
    private int _width = 10;
    private int _height = 10;
    private float _deadEndDensity = 0.5f;
    private float _branchingFactor = 0.5f;
    private float _solutionWindiness = 0.5f;

    public int Width
    {
        get => _width;
        set => _width = Math.Max(3, value);
    }

    public int Height
    {
        get => _height;
        set => _height = Math.Max(3, value);
    }

    public float DeadEndDensity
    {
        get => _deadEndDensity;
        set => _deadEndDensity = Math.Clamp(value, 0f, 1f);
    }

    public float BranchingFactor
    {
        get => _branchingFactor;
        set => _branchingFactor = Math.Clamp(value, 0f, 1f);
    }

    public float SolutionWindiness
    {
        get => _solutionWindiness;
        set => _solutionWindiness = Math.Clamp(value, 0f, 1f);
    }

    public int? Seed { get; set; }
}

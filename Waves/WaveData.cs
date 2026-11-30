using Godot;
using Godot.Collections;

[GlobalClass]
public partial class WaveData : Resource
{
    [Export] public Array<EnemyStats> EnemyTypes { get; set; } = new();
    [Export] public float SpawnInterval { get; set; } = 3f;
}

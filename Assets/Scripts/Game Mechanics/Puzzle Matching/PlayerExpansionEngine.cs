using UnityEngine;

public class PlayerExpansionEngine : ExpansionEngine
{
    public Movement playerMovement;

    protected override void HandleNewBlock(Transform blockTransform, Vector2Int spawnDirection)
    {
        var physics = blockTransform.GetComponent<BlockPhysics>();

        if (physics == null) return;

        playerMovement.AddGroundCheck(physics.groundCheck);
        physics.engine = this;

        var visuals = blockTransform.GetComponent<SquareVisualManager>();

        if (visuals == null) return;

        visuals.Begin(spawnDirection);
    }

    protected override void HandleRemovedBlock(Transform blockTransform)
    {
        var physics = blockTransform.GetComponent<BlockPhysics>();

        if (physics == null) return;

        playerMovement.RemoveGroundCheck(physics.groundCheck);
    }
}

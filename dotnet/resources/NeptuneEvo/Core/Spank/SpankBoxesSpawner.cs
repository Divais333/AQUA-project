using GTANetworkAPI;
using System.Collections.Generic;

public class SpankBoxesSpawner
{
    public static Vector3 SpankPosition = new Vector3(713.47766, 4094.2979, 33.6991);
    public static Stack<GTANetworkAPI.Object> _boxes = new Stack<GTANetworkAPI.Object>();

    public void RemoveAllBoxes()
    {
        while (_boxes.Count > 0)
        {
            var box = _boxes.Pop();
            NAPI.Entity.DeleteEntity(box);
        }
    }

    public void RemoveBox()
    {
        if (_boxes.Count > 0)
        {
            var box = _boxes.Pop();
            NAPI.Entity.DeleteEntity(box);
        }
    }

    public static List<(float distOffset, float zOffset)> PositionOffsets = new List<(float distOffset, float zOffset)>
{
    // Колонна 1
    (distOffset: 0.75f, zOffset: 0),
    (distOffset: 0.75f, zOffset: 0.5F),
    (distOffset: 0.75f, zOffset: 1.0F),
    (distOffset: 0.75f, zOffset: 1.5F),

    // Колонна 2
    (distOffset: 0, zOffset: 0),
    (distOffset: 0, zOffset: 0.5F),
    (distOffset: 0, zOffset: 1.0F),
    (distOffset: 0, zOffset: 1.5F),

    // Колонна 3
    (distOffset: -0.75f, zOffset: 0),
    (distOffset: -0.75f, zOffset: 0.5F),
    (distOffset: -0.75f, zOffset: 1.0F),
    (distOffset: -0.75f, zOffset: 1.5F),
};






    private static int _materialsPerBox;

    public static void ContainerBoxesSpawner(Vector3 position, Vector3 containerRotation, int countBox, List<(float distOffset, float zOffset)> positionOffsets)
    {
        _materialsPerBox = countBox / positionOffsets.Count;

        var boxRotation = containerRotation;

        for (int i = 0; i < positionOffsets.Count; i++)
        {
            var offsets = positionOffsets[i];
            var boxPosition = position + new Vector3(offsets.distOffset, 0, offsets.zOffset);

            _boxes.Push(NAPI.Object.CreateObject(NAPI.Util.GetHashKey("mj_az_box"), boxPosition, boxRotation));
        }
    }
}
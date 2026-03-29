using UnityEngine;

public static class LayerHelper
{
    private static int? _playerLayer;
    private static int? _vehicleLayer;

    public static int PlayerLayer
    {
        get
        {
            _playerLayer ??= LayerMask.NameToLayer("Players");
            return _playerLayer.Value;
        }
    }

    public static int VehicleLayer
    {
        get
        {
            _vehicleLayer ??= LayerMask.NameToLayer("Vehicle");
            return _vehicleLayer.Value;
        }
    }

    public static bool IsPlayer(this Collider collider)
    {
        return collider.gameObject.layer == PlayerLayer;
    }

    public static bool IsPlayer(this GameObject obj)
    {
        return obj.layer == PlayerLayer;
    }

    public static bool IsVehicle(this Collider collider)
    {
        return collider.gameObject.layer == VehicleLayer;
    }

    public static bool IsVehicle(this GameObject obj)
    {
        return obj.layer == VehicleLayer;
    }
}

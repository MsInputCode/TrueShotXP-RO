using TrueShotXP.Core;
using UnityEngine;

namespace TrueShotXP.Tracking
{
    internal static class VelocityResolver
    {
        public static Vec3 ToVec3(Vector3 v) => new Vec3(v.x, v.y, v.z);

        public static void CaptureShooterState(
            Player player,
            out Vec3 shooterVelocity,
            out Vec3 shipVelocity,
            out bool isOnShip)
        {
            // 1. Check if standing on a boat deck OR actively steering a ship rudder
            Ship? ship = player.GetStandingOnShip();
            if (ship == null && player.GetDoodadController() is ShipControlls shipControls)
            {
                ship = shipControls.m_ship;
            }

            if (ship != null)
            {
                isOnShip = true;
                Vector3 sv = GetShipVelocity(ship);
                shipVelocity = ToVec3(sv);
                shooterVelocity = shipVelocity;
                return;
            }

            isOnShip = false;
            shipVelocity = new Vec3(0f, 0f, 0f);

            // 2. Check if mounted (OdinHorse, Lox, Asksvin use Sadle controller)
            if (player.GetDoodadController() is Sadle sadle)
            {
                Character? mountCharacter = sadle.GetCharacter();
                if (mountCharacter != null)
                {
                    shooterVelocity = ToVec3(GetCharacterVelocity(mountCharacter));
                    return;
                }
            }

            // 3. On foot
            shooterVelocity = ToVec3(GetCharacterVelocity(player));
        }

        public static Vec3 CaptureTargetVelocity(Character? targetCharacter)
        {
            if (targetCharacter == null)
                return new Vec3(0f, 0f, 0f);

            return ToVec3(GetCharacterVelocity(targetCharacter));
        }

        private static Vector3 GetCharacterVelocity(Character character)
        {
            Rigidbody? body = character.GetComponent<Rigidbody>();
            if (body != null && !body.isKinematic)
            {
                return body.linearVelocity;
            }

            return character.GetVelocity();
        }

        private static Vector3 GetShipVelocity(Ship ship)
        {
            Rigidbody? body = ship.GetComponent<Rigidbody>();
            if (body != null)
            {
                return body.linearVelocity;
            }

            return Vector3.zero;
        }
    }
}

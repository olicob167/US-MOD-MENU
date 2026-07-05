using US.Classes;
using System;
using System.Numerics;
using static US.Menu.Main;

namespace US.Mods
{
    public class Movement : IMovement
    {
        public static void Fly()
        {
            if (ControllerInputPoller.instance.rightControllerPrimaryButton)
            {
                GTPlayer.Instance.transform.position += GorillaTagger.Instance.headCollider.transform.forward * Time.deltaTime * Settings.Movement.flySpeed;
                GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
            }
        }

        public static GameObject platl;
        public static GameObject platr;
       

        public static void Platforms()
        {
            if (ControllerInputPoller.instance.leftGrab)
            {
                if (platl == null)
                {
                    platl = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    platl.transform.localScale = new Vector3(0.025f, 0.3f, 0.4f);
                    platl.transform.position = TrueLeftHand().position;
                    platl.transform.rotation = TrueLeftHand().rotation;

                    FixStickyColliders(platl);

                    ColorChanger colorChanger = platl.AddComponent<ColorChanger>();
                    colorChanger.colors = US.Settings.backgroundColor;
                }
                else
                {
                    if (platl != null)
                    {
                        Object.Destroy(platl);
                        platl = null;
                    }
                }
            }

            if (ControllerInputPoller.instance.rightGrab)
            {
                if (platr == null)
                {
                    platr = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    platr.transform.localScale = new Vector3(0.025f, 0.3f, 0.4f);
                    platr.transform.position = TrueLeftHand().position;
                    platr.transform.rotation = TrueLeftHand().rotation;

                    FixStickyColliders(platr);

                    ColorChanger colorChanger = platr.AddComponent<ColorChanger>();
                    colorChanger.colors = StupidTemplate.Settings.backgroundColor;
                }
                else
                {
                    if (platr != null)
                    {
                        Object.Destroy(platr);
                        platr = null;
                    }
                }
            }
        }

        internal static void Noclip()

          // Checks if the right trigger is pressed to toggle noclip
         if (controllerInputPoller.instance.rightControllerIndexFloat > 0.1f)
         {
    MeshCollider[] colliders = Resources.FindObjectsOfTypeAll<MeshCollider>();
    foreach (MeshCollider collider in colliders)
         {
        collider.enabled = false; // Disables physical walls
    }
}

bool v = true;

bool v = v;

bool v1 = v;

bool v1 = v;else
{
    MeshCollider[] colliders = Resources.FindObjectsOfTypeAll<MeshCollider>();
    foreach (MeshCollider collider in colliders)
    {
        collider.enabled = v; // Re-enables physical walls
    
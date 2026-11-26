using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;

public static class HeadsetSimulatorSwitch
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Verifier()
    {
        if (XRSettings.isDeviceActive && XRInteractionSimulator.instance != null)
            Object.Destroy(XRInteractionSimulator.instance.gameObject);
    }
}

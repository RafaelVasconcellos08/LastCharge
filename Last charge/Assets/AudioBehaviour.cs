
using UnityEngine;

public class AudioBehaviour : StateMachineBehaviour
{
    public enum TipoSom
    {
        Passos,
        Ataque
    }

    public TipoSom tipoSom;

    override public void OnStateEnter(
        Animator animator,
        AnimatorStateInfo stateInfo,
        int layerIndex)
    {
        if (AudioManager.Instance == null)
            return;

        switch (tipoSom)
        {
            case TipoSom.Passos:
                AudioManager.Instance.IniciarPassos();
                break;

            case TipoSom.Ataque:
                AudioManager.Instance.TocarAtaque();
                break;
        }
    }

    override public void OnStateExit(
        Animator animator,
        AnimatorStateInfo stateInfo,
        int layerIndex)
    {
        if (AudioManager.Instance == null)
            return;

        if (tipoSom == TipoSom.Passos)
            AudioManager.Instance.PararPassos();
    }
}


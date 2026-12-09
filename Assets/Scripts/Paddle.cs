using UnityEngine;
using UnityEngine.InputSystem;

public class Paddle : MonoBehaviour
{
    public Rigidbody2D body2d; //Riferimento al RigidBody nell'Inspector
    public float speed = 8;

    //Limite sull'asse Y (superiore e inferiore) oltre il quale la paletta si ferma
    public float limitY = 3.5f;

    //Tasti (Input System). Paletta Sinistra: W / S - Paletta Destra: Freccia su / Freccia giu
    //Tasti da usare:
    public string upBinding = "<Keyboard>/w";
    public string downBinding = "<Keyboard>/s";

    //Azioni che ascoltano
    InputAction upAction;
    InputAction downAction;

    //Viene chiamata una sola volta appena l'oggetto carica
    private void Awake()
    {
        //Creo delle azioni di tipo button per collegarle al tasto scritto in upBinding
        upAction = new InputAction(type: InputActionType.Button, binding: upBinding);
        downAction = new InputAction(type: InputActionType.Button, binding: downBinding);
    }

    //Chiamato quando il componente si attiva
    private void OnEnable()
    {
        upAction.Enable(); //Serve per abilitare l'azione se no non inizia a leggere
        downAction.Enable(); 
    }
    //Chiamato quando il componente é disattivato
    private void OnDisable()
    {
        upAction.Disable(); //Serve per spegnere le azioni
        downAction.Disable();
    }

    //Eseguito ad intervalli fissi 
    public void FixedUpdate()
    {
        float velocityY = 0; //Quando non si preme nulla

        //Se si preme up modifica la y in positivo (verso l'alto) altrimenti se si preme down la modifica in negativo (verso il basso)
        if (upAction.IsPressed() && transform.position.y < limitY)
            velocityY = speed;
        else if (downAction.IsPressed() && transform.position.y > -limitY)
            velocityY = -speed;

        body2d.linearVelocityY = velocityY;

        //Evita di superare il limite anche di pochissimo
        Vector2 pos = body2d.position; //Copia la posizione attuale della paletta
        pos.y = Mathf.Clamp(pos.y, -limitY, limitY); //Costringe la posizione a rimanere entro dei limiti in maniera millimentrica
        body2d.position = pos; //Copia la posizione modificata in quella che deve essere l'attuale della paletta
    }
}

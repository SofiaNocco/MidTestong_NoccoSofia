using UnityEngine;

public class Ball : MonoBehaviour
{
    public Rigidbody2D body2d;
    public float speed = 6; //Velocitá pallina

    bool launched = false; //True se la pallina é in movimento folse se é ferma al centro

    //Riporta la pallina al centro e la tiene ferma finché non viene chiamato Launch()
    public void ResetPosition() //public perché la chiama il GameManager
    {
        launched = false;
        //Rimette la pallina ferma al centro
        body2d.linearVelocity = Vector2.zero;
        transform.position = Vector3.zero;
    }

    //Fa partire la pallina a 45 gradi random
    public void Launch()
    {
        //50% di possibilitá per ogni verso (destra/sinistra, sopra/sotto)
        float directionX = UnityEngine.Random.value < 0.5f ? -1 : 1;
        float directionY = UnityEngine.Random.value < 0.5f ? -1 : 1;

        //speedX e speedY uguali = traiettoria a 45 gradi
        float speedX = directionX * speed;
        float speedY = directionY * speed;

        body2d.linearVelocity = new Vector2(speedX, speedY); //Assegna la velocitá al RigidBody e la fisica muove la pallina
        launched = true; //Mette a true il fatto che é stata lanciata la pallina
    }

    public void FixedUpdate()
    {
        //Esce subito se la pallina é ferma perché non serve fare niente
        if (!launched)
            return;

        //Mantiene la velocita' sempre costante
        if (body2d.linearVelocity != Vector2.zero)
        {
            float currentSpeed = Mathf.Sqrt(2) * speed;
            body2d.linearVelocity = body2d.linearVelocity.normalized * currentSpeed; //.normalized tiene la direzuone, currentSpeed le da la velocitá che é voluta (costante)
        }
    }
}

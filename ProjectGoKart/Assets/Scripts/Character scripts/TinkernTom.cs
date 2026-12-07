using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class TinkernTom : MonoBehaviour
{
    public float powerUp = 0, dash =0;
    public int datime,explosion;
    public GameObject tathrow, boom;
    public GameObject pasBarHalf, pasBarFull, tier1BarHalf, tier1BarFull;
    bool enoughSlices = true;

    public bool isPlayer1,isPlayer2;

    public NewInputDriving kart;

    //public GameObject dashu, spuke;

    public int ani;
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "PowerUp" && enoughSlices == true) { powerUp = powerUp + 1; }
    }
    private void Start()
    {
        kart = GetComponent<NewInputDriving>();
    }

    public void OnPowerOne(InputAction.CallbackContext context)
    {
        if (context.started) Debug.Log($"Boom");
    }
    public void OnPowerTwo(InputAction.CallbackContext context)
    {
        if (context.started) Debug.Log($"You see me?");
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        if (powerUp == 0) { pasBarHalf.SetActive(false); pasBarFull.SetActive(false); tier1BarHalf.SetActive(false); tier1BarFull.SetActive(false); }
            //moveX(spuke.GetComponent<RectTransform>(), -250, ani); }// }
        if (dash == 0) { StartCoroutine(Always()); }
        //if (dash >= 2) 
        //{
        //    //LeanTween.moveX(dashu, 0, 1);
        //    if (isPlayer1 == true)
        //    {
        //       if (Input.GetAxis("Dash") > 0)
        //        {
        //            StartCoroutine(Passive());
        //        }
        //    }
        //    //if (InputAction.)
        //    if (isPlayer2 == true)
        //    {
        //        if (Input.GetAxis("Passive2") == 1)
        //        {
        //            StartCoroutine(Passive());
        //        }
        //    }
        //}
        //if (powerUp >= 4) for 2nd power up
        //{ 
        //    icon2.SetActive(true);

        //    if (isPlayer1 == true)
        //    {
        //        if (Input.GetAxis("Tier1") == 1)
        //        {
        //            StartCoroutine(Lasso());
        //        }
        //    }
        //    if (isPlayer2 == true)
        //    {
        //        if (Input.GetAxis("p2Tier1") == 1)
        //        {
        //            StartCoroutine(Lasso());
        //        }
        //    }
        //}
        if (powerUp == 1) { tier1BarHalf.SetActive(true); }
            //RectTransform. .moveX(spuke.GetComponent<RectTransform>(), -125, ani); }
        if (powerUp == 2)
        {
            tier1BarFull.SetActive(true);
            enoughSlices = false;
            //LeanTween.moveX(spuke.GetComponent<RectTransform>(), 0, ani);
            if (isPlayer1 == true)
            {
                if (Input.GetAxis("Tier2") == 1)
                {
                    StartCoroutine(Spew());
                }
            }
            if (isPlayer2 == true)
            {
                if (Input.GetAxis("p2Tier2") == 1 )
                {
                    StartCoroutine(Spew());
                }
            }
        }
        
        
        //if (powerUp == 0) { icon1.SetActive(false);  }
        if (powerUp > 2) { powerUp = 2; }

    }

    IEnumerator Always()
    {
        yield return new WaitForSeconds(3);
        dash = 1;
        pasBarHalf.SetActive(true);
        //LeanTween.moveX(dashu.GetComponent<RectTransform>(), -125,ani);
        yield return new WaitForSeconds(3);
        dash = 2;
        pasBarFull.SetActive(true);
        pasBarHalf.SetActive(false);
        //LeanTween.moveX(dashu.GetComponent<RectTransform>(), 0, ani);
    }
    public IEnumerator Passive()//Button RB
    {

        //on
        boom.SetActive(true);
        dash = dash - 2;
        StartCoroutine(this.GetComponent<NewInputDriving>().Dash());
        enoughSlices = true;
        //LeanTween.moveX(dashu.GetComponent<RectTransform>(), -250f, ani);
        yield return new WaitForSeconds(explosion);
        //off
        //this.GetComponent<BasicKartMove>().speed = 50;
        //icon1.SetActive(false);
        boom.SetActive(false);
        this.GetComponent<NewInputDriving>().currentSpeed1 = this.GetComponent<NewInputDriving>().speed;
    }
    IEnumerator Lasso()//button x
    {
        //this is tier 2 thing
        //on
        //tathrow.SetActive(true);
        powerUp = powerUp - 4;
        enoughSlices = true;

        print("beep");
        yield return new WaitForSeconds(datime);
        //off

        print("boop");
        //icon3.SetActive(false);
        //tathrow.SetActive(false);

    }

    IEnumerator Spew()//Button y
    {

        //on
        tathrow.SetActive(true);
        powerUp = 0;
        enoughSlices = true;
        yield return new WaitForSeconds(datime);
        //off
        //LeanTween.moveX(spuke.GetComponent<RectTransform>(), -250, ani);
        //icon2.SetActive(false); 
        //icon3.SetActive(false);
        tathrow.SetActive(false);
    }
}

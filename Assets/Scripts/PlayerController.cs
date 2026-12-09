using UnityEngine;
using Photon.Pun; //
using HashTable = ExitGames.Client.Photon.Hashtable;
using Photon.Realtime;
using UnityEngine.UI;
using TMPro;
using System.Text;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using System.Collections;
using System;


public class PlayerController : MonoBehaviourPunCallbacks
{
    private Transform _transform;
    public PhotonView _pv;
    private Rigidbody2D _rb;
    private int turn;
    bool isMyTurn = false;

    public float speed;
    public float jumpPower;
    public int jumpCount = 0;
    public int teamJumpCount = 0;
    public int stocks = 3;
    public float canJump = -2f;
    public float cooldownTimer;
    public float cooldownDuration = 0.5f; // Cooldown duration in seconds
    public bool isJumping = false;
    GameSceneManager _gm;

    [SerializeField]
    private Image stocks_image;

    [SerializeField]

    private TextMeshProUGUI name_Text;
    [SerializeField]
    private TextMeshProUGUI pingLead_Text;
    [SerializeField]
    private TextMeshProUGUI pingDropBack_Text;







    void Start()
    {
        _transform = this.transform;
        _pv = this.gameObject.GetComponent<PhotonView>();
        _rb = this.gameObject.GetComponent<Rigidbody2D>();
        _gm = GameObject.Find("GameSceneManager").GetComponent<GameSceneManager>();

        // This check is slightly different in the video.
        // A better way to handle this is shown in the Update method.
        stocks = 3;
        if (_pv.IsMine)
        {
            HashTable properties = new HashTable();
            properties["stocks"] = stocks;

            _pv.Owner.SetCustomProperties(properties);
        }
        if (_pv != null && _pv.Owner != null && name_Text != null)
           {
            Debug.Log("PhotonView: " + (_pv != null));
            Debug.Log("Photon Owner: " + (_pv != null && _pv.Owner != null));
            Debug.Log("Name Text: " + (name_Text != null));
            // This prevents the NullReferenceException on all other clients.
            name_Text.text = _pv.Owner.NickName;
            isJumping = false;
        }
    }

    void Update()
    {
        if (_pv.IsMine)
        {
            Control();
            if (_transform.position.y < -5)
            {
                Dead();
            }
        }
    }

    void Control()
    {
        isMyTurn = PhotonNetwork.LocalPlayer.ActorNumber == _gm.currentTurn;

        if (!isMyTurn)
            return;
        if (Input.GetKeyDown(KeyCode.Space) && !isJumping)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpPower);

            isJumping = true;
            _gm.UpdateJumpCounter();
            canJump = Time.time + cooldownDuration; // Set the next time the player can jump

        }

        if (isJumping)
        {
            if (Input.GetKey(KeyCode.LeftArrow))
                _transform.position += Vector3.left * speed * Time.deltaTime;

            if (Input.GetKey(KeyCode.RightArrow))
                _transform.position += Vector3.right * speed * Time.deltaTime;
        }
    }



    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_pv != null && _pv.IsMine)
        {
            if (collision.gameObject.CompareTag("Ground") && isJumping && isMyTurn)
            {
                Debug.Log("Ground Detected - Reset Jump");
                isJumping = false;

                if (isMyTurn)
                {
                    _gm.SwitchTurn();
                }
            }/*
            if (collision.gameObject.CompareTag("Player"))
            {
                if (collision.relativeVelocity.magnitude > 5f)
                {
                    // If the collision is strong enough, reduce stocks
                    stocks--;
                    HashTable properties = new HashTable();
                    properties["stocks"] = stocks;
                    _pv.Owner.SetCustomProperties(properties);

                    //UpdateStockBar();

                }
            }*/
        }
    }
    void StockColorChange()
    {
        if (stocks_image != null)
        {
            if (stocks == 2)
            {
                stocks_image.color = Color.yellow;
            }
            else if (stocks == 1)
            {
                stocks_image.color = Color.red;
            }
            else
            {
                stocks_image.color = Color.green;
            }
        }
    }


    public void Dead()
    {
        PhotonNetwork.Destroy(this.gameObject);
        _gm.CallRpcLocalPlayerDead();

    }

    [PunRPC]
  

    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_pv != null && _pv.IsMine)
        {
            if (collision.CompareTag("Goal"))
            {
                _gm.CallRPCPlayerReachedGoal(PhotonNetwork.LocalPlayer.ActorNumber);
            }
        }
    }
   /* public void UpdateStockBar()
    {
       if (stocks_image != null)
        {
            stocks_image.fillAmount = (float)stocks / 3f; // Assuming 3 is the max stocks
        }
       if (stocks <= 0)
        {
            Dead();
        }
       if (_pv.IsMine && stocks <= 0)
        {
            Dead();
        }
       StockColorChange();
    }*/
    
        public override void OnPlayerPropertiesUpdate(Player targetPlayer, HashTable changedProps)
    {
        if (targetPlayer == _pv.Owner)
        {

            stocks = (int)changedProps["stocks"];
            print(targetPlayer.NickName + ":" + stocks.ToString());
            //UpdateStockBar();
        }
    }




}
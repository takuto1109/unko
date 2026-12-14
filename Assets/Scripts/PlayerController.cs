using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{

    public static StarCounter Instance => instance;
    private static StarCounter instance;

    [Header("プレイヤー操作")]
    [Tooltip("入力"), SerializeField]
    private InputActionReference moveAction;
    [Tooltip("ジャンプ入力"), SerializeField]
    private InputActionReference jumpActionRef;
    [Tooltip("移動速度"), SerializeField]
    private float moveSpeed = 5.0f;
    [Tooltip("ブースと時間"), SerializeField]
    private float boostDuration = 2.0f;
    [Tooltip("ブースト速度加算倍率"), SerializeField]
    private float boostMultiplier = 1.0f;
    [Tooltip("ジャンプ力"), SerializeField]
    private float jumpPower = 5.0f;
    [Tooltip("回転速度"), SerializeField, Range(0.0f, 0.3f)]
    private float rotationSmoothTime = 0.12f;
    [Header("重力")]
    [Tooltip("常にかけ続ける最小重力"), SerializeField]
    private float minGravity = 2.0f;
    [Tooltip("重力最大値"), SerializeField]
    private float maxGravity = 10.0f;

    // 移動 
    private float rotationVelocity = 0.0f;  // 現在回転速度 
    private float targetRotation = 0.0f;    // 入力から得た角度
    private float currentSpeed  = 0.0f;  //移動速度

    // ブースト 
    private float currentBoostSpeed = 0.0f; // 現在のブースト速度 
    private float boostTimer = 0.0f;        // ブースト残り時間

    // 重力 
    private float gravity = 0.0f;

    //入力
    private Vector2 input;

    private CharacterController cc;
    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cc = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {


        // 「移動」アクションの入力値を取得 
        input = moveAction.action.ReadValue<Vector2>();

        Boost();    // ブースト
        Gravity();  // 重力 
        Jump();     // ジャンプ 
        Move();     // 移動
        Rotate(); //回転
        SetAnimation(); //アニメーション設定

    }
    private void Move()
    {
        //現在の移動量を設定
        currentSpeed = moveSpeed * input.magnitude;

        //キャラの移動
        float speed = currentSpeed * Time.deltaTime;
        Vector3 vertical = new Vector3(0.0f, gravity, 0.0f) * Time.deltaTime;


        // 移動軸
        Vector3 axis = Quaternion.Euler(0.0f, targetRotation, 0.0f) * Vector3.forward;

        //移動
        Vector3 move = speed * axis;
        Vector3 boost = move * currentBoostSpeed;
        cc.Move(move + vertical + boost);
    }

    private void Boost()
    {
        if(boostTimer > 0.0f)
        {
            currentBoostSpeed = moveSpeed * boostMultiplier * Time.deltaTime;
            boostTimer -= Time.deltaTime;
        }
        else
        {
            currentBoostSpeed = 0.0f;
            boostTimer = 0.0f;
        }
    }
    public void GetStar()
    {
        // ブースト発生 
        boostTimer = boostDuration;
    }
    // ジャンプ 
    private void Jump()
    {
        // プレイヤーが地面に付いているか 
        bool isGrounded = cc.isGrounded;

        // ジャンプボタンを入力したか 
        bool inputJump = jumpActionRef.action.WasPressedThisFrame();

        // 両方が true の場合、上方向に加速度を付ける 
        if (isGrounded && inputJump)
        {
            gravity = jumpPower;
        }
    }
    // 重力 
    private void Gravity()
    {
        // 地面に接していないは重力発生 
        if (!cc.isGrounded)
        {
            // Physics.gravity.y は Edit->ProjectSettings->Physics->Settings->Gravityの値を参照
            
            gravity += Physics.gravity.y * Time.deltaTime;

            // 重力最大値以上にならないように修正する。 
            if (gravity < -maxGravity)
            {
                gravity = -maxGravity;
            }
        }
        else
        {
            // 少し下方向に力を加える事で、地面判定をより強固な物にする 
            gravity = -minGravity;
        }
    }
    private void Rotate()
    {
        //入力値があれば回転を行う
        if(input.magnitude != 0.0f)
        {
            //スティック入力から向いている方向をラジアンで求め、度に変換
            float inputRotate = Mathf.Atan2(input.x, input.y) * Mathf.Rad2Deg;

            //現在の回転地に入力回転を代入
            targetRotation = inputRotate + Camera.main.transform.eulerAngles.y;
            //入力方向へなめらかに回転を行う
            float rotation = Mathf.SmoothDampAngle(transform.eulerAngles.y,
                targetRotation, ref rotationVelocity, rotationSmoothTime);

            //プレイヤーに回転させる
            transform.rotation = Quaternion.Euler(0.0f, rotation, 0.0f);
        }
    }

    //移動速度をアニメーション側に設定
    private void SetAnimation()
    {
        //移動速度によってアニメージョン変更
        animator.SetFloat("Speed", currentSpeed / moveSpeed);
        animator.SetBool(
            "Ground",
            cc.isGrounded
            );
    }

}


using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

[DefaultExecutionOrder(100)]
[RequireComponent(typeof(CharacterController), typeof(FirstPersonController))]
public sealed class PlayerAnimationSaiganov : MonoBehaviour
{
    [SerializeField] private Camera firstPersonCamera;
    [SerializeField] private Camera thirdPersonCamera;
    [SerializeField] private Renderer originalVisual;

    private static readonly int Speed = Animator.StringToHash("Speed");
    private static readonly int Jump = Animator.StringToHash("Jump");
    private static readonly int Grounded = Animator.StringToHash("Grounded");
    private static readonly int Crouch = Animator.StringToHash("Crouch");
    private static readonly int Wave = Animator.StringToHash("Wave");

    private readonly RaycastHit[] cameraHits = new RaycastHit[16];
    private CharacterController motor;
    private FirstPersonController player;
    private Animator avatar;
    private SkinnedMeshRenderer[] avatarMeshes;
    private bool thirdPerson;
    private bool ascending;

    private void Awake()
    {
        motor = GetComponent<CharacterController>();
        player = GetComponent<FirstPersonController>();
        var prefab = Resources.Load<GameObject>("AmyAvatarSaiganov");
        if (prefab == null)
        {
            enabled = false;
            return;
        }

        var character = Instantiate(prefab, transform);
        character.transform.localPosition = motor.center - Vector3.up * (motor.height * .5f);
        avatar = character.GetComponent<Animator>();
        avatarMeshes = avatar.GetComponentsInChildren<SkinnedMeshRenderer>();
        if (originalVisual != null)
            originalVisual.enabled = false;
        SetAvatarVisible(false);
    }

    private void Update()
    {
        if (!player.enabled || Time.timeScale == 0f)
            return;

        var keyboard = Keyboard.current;
        if (keyboard?.vKey.wasPressedThisFrame == true)
            SetThirdPerson(!thirdPerson);

        Vector3 velocity = motor.velocity;
        Vector3 horizontal = new Vector3(velocity.x, 0f, velocity.z);
        float speed = horizontal.magnitude;
        bool grounded = motor.isGrounded;
        bool crouching = grounded && speed < .15f && keyboard != null &&
            (keyboard.leftCtrlKey.isPressed || keyboard.rightCtrlKey.isPressed);

        avatar.SetFloat(Speed, speed, .07f, Time.deltaTime);
        bool movingUp = !grounded && velocity.y > .5f;
        if (movingUp && !ascending)
            avatar.SetTrigger(Jump);
        ascending = movingUp;
        avatar.SetBool(Grounded, grounded);
        avatar.SetBool(Crouch, crouching);
        if (grounded && !crouching && speed < .15f && !avatar.IsInTransition(0) &&
            avatar.GetCurrentAnimatorStateInfo(0).IsName("Idle") && keyboard?.gKey.wasPressedThisFrame == true)
            avatar.SetTrigger(Wave);

        Vector3 facing = speed > .15f ? horizontal : transform.forward;
        avatar.transform.rotation = Quaternion.RotateTowards(avatar.transform.rotation,
            Quaternion.LookRotation(facing), 720f * Time.deltaTime);
    }

    private void LateUpdate()
    {
        if (!thirdPerson || !player.enabled || Time.timeScale == 0f)
            return;

        Vector3 pivot = transform.position + Vector3.up * .32f;
        Quaternion view = firstPersonCamera.transform.rotation;
        Vector3 offset = view * new Vector3(.65f, .32f, -2.35f);
        float distance = offset.magnitude;
        Vector3 direction = offset / distance;
        int hits = Physics.SphereCastNonAlloc(pivot, .19f, direction, cameraHits, distance,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < hits; i++)
        {
            if (!cameraHits[i].transform.IsChildOf(transform))
                distance = Mathf.Min(distance, cameraHits[i].distance);
        }

        Vector3 position = pivot + direction * distance;
        Vector3 aim = pivot + view * Vector3.forward * 3f - Vector3.up * .55f;
        thirdPersonCamera.transform.SetPositionAndRotation(position, Quaternion.LookRotation(aim - position));
        SetAvatarVisible(distance > .95f);
    }

    private void SetThirdPerson(bool enabled)
    {
        thirdPerson = enabled;
        firstPersonCamera.enabled = !enabled;
        thirdPersonCamera.enabled = enabled;
        SetAvatarVisible(enabled);
    }

    private void SetAvatarVisible(bool visible)
    {
        foreach (var mesh in avatarMeshes)
            mesh.shadowCastingMode = visible ? ShadowCastingMode.On : ShadowCastingMode.ShadowsOnly;
    }
}

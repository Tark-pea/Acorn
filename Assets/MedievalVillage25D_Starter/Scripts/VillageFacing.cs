// Medieval Village 2.5D: screen facing, actor animation and ground-Y sorting for one sprite family.
using UnityEngine;

namespace RetroForge.MedievalVillage25D
{
    public enum Facing { Down = 0, Right = 1, Up = 2, Left = 3 }

    /// <summary>
    /// Shows the sprite and contact shadow of the chosen screen facing. On characters and animals it also
    /// plays the Animator state "motion_facing" (for example "walk_left") in Play mode.
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public class VillageFacing : MonoBehaviour
    {
        /// <summary>Sorting order of contact shadows: above the ground (-32768), below every sprite.</summary>
        public const int ContactSortingOrder = -32000;
        const float PixelsPerUnit = 64f;

        [Tooltip("Screen direction the sprite faces.")]
        public Facing facing = Facing.Down;
        [Tooltip("Characters and animals: idle or walk; sheep and hen also eat.")]
        public string motion = "idle";
        [Tooltip("Sort by ground Y every frame: lower on screen draws in front.")]
        public bool sortByGroundY = true;
        [Tooltip("Added to the Y-sorted order, for example to keep one sprite above another at the same Y.")]
        public int sortingOffset;

        [Header("Set up by the pack")]
        public SpriteRenderer body;
        public SpriteRenderer contact;
        [Tooltip("Down, right, up, left. Animated actors: the first idle frame of each facing.")]
        public Sprite[] sprites = new Sprite[4];
        [Tooltip("Contact shadow per facing: down, right, up, left.")]
        public Sprite[] contacts = new Sprite[4];

        Animator animator;
        string playingMotion;
        bool dirty;

        /// <summary>Animator state for the current motion and facing, for example "walk_left".</summary>
        public string StateName => motion + "_" + facing.ToString().ToLowerInvariant();

        public void SetFacing(Facing value)
        {
            facing = value;
            Apply();
        }

        public void SetMotion(string value)
        {
            motion = value;
            Apply();
        }

        /// <summary>The facing closest to a movement direction in world space (Y up).</summary>
        public static Facing FacingFor(Vector2 direction)
        {
            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
                return direction.x > 0f ? Facing.Right : Facing.Left;
            return direction.y > 0f ? Facing.Up : Facing.Down;
        }

        void OnEnable()
        {
            animator = GetComponent<Animator>();
            playingMotion = null;
            Apply();
        }

        // Renderer changes are not allowed inside OnValidate; apply them on the next update.
        void OnValidate() => dirty = true;

        void Update()
        {
            if (!dirty) return;
            dirty = false;
            Apply();
        }

        void LateUpdate() => UpdateSorting();

        /// <summary>Sets the body sorting order from the ground Y (only when sortByGroundY is on).</summary>
        public void UpdateSorting()
        {
            if (sortByGroundY && body != null)
                body.sortingOrder = Mathf.Clamp(sortingOffset - Mathf.RoundToInt(transform.position.y * PixelsPerUnit),
                                                ContactSortingOrder + 1, 32767);
        }

        /// <summary>Shows the current facing; in Play mode actors switch to the matching Animator state.</summary>
        public void Apply()
        {
            int index = (int)facing;
            if (contact != null && contacts != null && index < contacts.Length)
            {
                contact.sprite = contacts[index];
                if (sortByGroundY) contact.sortingOrder = ContactSortingOrder;
            }
            if (Application.isPlaying && animator != null && animator.runtimeAnimatorController != null)
            {
                int state = Animator.StringToHash(StateName);
                if (!animator.HasState(0, state)) return;
                // Turning keeps the step: a walk continues from the same point of its cycle.
                float time = motion == playingMotion ? animator.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f : 0f;
                animator.Play(state, 0, time);
                playingMotion = motion;
                return;
            }
            if (body != null && sprites != null && index < sprites.Length) body.sprite = sprites[index];
        }
    }
}

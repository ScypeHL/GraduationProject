using UnityEngine;

public class AbilityHitboxController : MonoBehaviour
{
    BoxCollider collider;
    
    Character enemycharacter;
    Character character;
    Animate animate;

    public AbilityList abilities;
    Ability ability;

    [SerializeField] GameObject markerObject;
    GameObject marker;
    float angle;

    private void Awake()
    {
        abilities = new AbilityList("Melee");
        marker = gameObject.transform.GetChild(0).GetChild(0).gameObject;
    }

    void Start()
    {
        animate = GetComponentInParent<Animate>();
        character = GetComponentInParent<Character>();
        
        collider = GetComponent<BoxCollider>();
        collider.size = new Vector3(1f, 2f, 1f);
        collider.center = new Vector3(0, 0f, 0);
        collider.enabled = false;
    }

    private void Update() 
    {
        abilities.apply_cooldown_reduction();
        check_long_attack_interval(ability);
    }

    public AbilityList get_abilities() 
    {
        return abilities;
    }

    public Ability get_ability(int id) 
    {
        switch (id)
        {
            case 1:
                return abilities.ab1;
            case 2:
                return abilities.ab2;
            case 3:
                return abilities.ab3;
            case 4:
                return abilities.ab4;
            default:
                break;
        }
        return null;
    }

    public void ExecuteAbility(int id)
    {
        ability = get_ability(id);
        if (ability.cooldownRemain <= 0)
        {
            set_hitbox_placement(ability);
            ability.isApplied = true;
            animate.play_attack((AttackType)id);
            character.transform.rotation = Quaternion.Euler(0, -angle + 90, 0);
            gameObject.transform.localRotation = Quaternion.Euler(0, 0, 0);

            abilities.set_cooldown_remain(ability);
            collider.size = new Vector3(ability.w, collider.size.y, ability.h);
            collider.enabled = true;
            /*if(id == 4) character.gameObject.transform.position = new Vector3(
                character.gameObject.transform.localPosition.x + 1,
                character.gameObject.transform.position.y,
                character.gameObject.transform.position.z);*/
        }
        marker.SetActive(false);
    }

    public void show_marker(int id) 
    {
        Vector3 diff = MouseInput.instance.mouseInputPos - character.transform.position;
        angle = Mathf.Atan2(diff.z, diff.x);
        angle = angle / Mathf.PI * 180;

        //Quaternion rotation = Quaternion.LookRotation(diff, Vector3.right);
        //markerObject.transform.localRotation = rotation;
        //hitboxMarker.transform.Rotate(0, 0, rotation.z, Space.Self);
        gameObject.transform.rotation = Quaternion.Euler(0, -angle + 90, 0);

        ability = get_ability(id);
        marker.gameObject.SetActive(true);
        marker.transform.localScale = new Vector3(ability.w, ability.h, 1);
        
        if (ability.hitboxPlacement == HitboxPlacement.CENTRAL)
        {
            marker.transform.localPosition = new Vector3(
                marker.transform.localPosition.x,
                0,
                marker.transform.localPosition.z);
        }else
        {
            marker.transform.localPosition = new Vector3(
                marker.transform.localPosition.x,
                ability.h / 2,
                marker.transform.localPosition.z);
        }
    }

    public void hide_marker() 
    {
        marker.SetActive(false);
    }

    public void check_long_attack_interval(Ability ability) 
    {
        abilities.execute_ability_overtime();
        if (ability != null) animate.set_bool("isStillAttacking", ability.isApplied);
        if (ability != null && ability.hitboxTrigger)
        {
            print("attacked!");
            set_hitbox_placement(ability);
            collider.size = new Vector3(ability.w, collider.size.y, ability.h);
            collider.enabled = true;
            ability.hitboxTrigger = false;
        }
    }

    public void set_hitbox_placement(Ability ability)
    {
        switch (ability.hitboxPlacement)
        {
            case HitboxPlacement.FORWARD:
                collider.center = new Vector3(0, 0f, ability.h / 2);
                break;
            case HitboxPlacement.CENTRAL:
                collider.center = new Vector3(0, 0f, 0);
                break;
            default:
                print("Leaked out of switch in AbilityHitboxController");
                break;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<Character>() == null) return;
        enemycharacter = collision.gameObject.GetComponent<Character>();
        if (collision.gameObject.GetComponent<PlayerInputs>() == null) 
        {
            enemycharacter.TakeDamage(character, ability.damageScale);
        }
        collider.enabled = false;
    }

    void OnCollisionExit(Collision collision)
    {
        enemycharacter = null;
        collider.enabled = false;
    }
}

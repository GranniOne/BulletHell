using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;


public class weaponHolder : MonoBehaviour
{

    public Weapon activeWeapon;
    public Weapon startWeapon;

    public float throwForce = 10f;

    [SerializeField]
    Transform meleeHitBoxPos;

    public SpriteRenderer spriteRenderer;
    public Transform weaponSpriteTransform;
    public Collider2D WallCollision;

    [SerializeField]
    GameObject droppedWeaponPrefab;
    [SerializeField]
    GameObject thrownWeaponPrefab;

    [SerializeField] GameObject AmmoImageHolder;
    private List<Image> ammoImagesList = new List<Image>();
    

    [SerializeField] Animator animator;

    Transform canvasTransform;
    public bool canShoot = true;
    
    private void Awake()
    {
        activeWeapon = Object.Instantiate(startWeapon);
        canvasTransform = GameObject.Find("Canvas").transform;
        updateSprite();
    }

    public void updateSprite()
    {

        if (activeWeapon != null){
            spriteRenderer.sprite = activeWeapon.weaponSprite;
            weaponSpriteTransform.localRotation = Quaternion.Euler(0,0,0);
        }else{
            spriteRenderer.sprite = null;
        }

    }

    Vector3 mousePosition;

    private void Update(){
        // bruger input
        UserInput();
        

        // tildeler firepoint værdien til våbnet
        if (activeWeapon != null && activeWeapon.firePoint == null){
            activeWeapon.firePoint = gameObject.GetComponent<Transform>();
            activeWeapon.meleeHitBoxPos = meleeHitBoxPos;
        }


        // sørger for at våbnet peger på musen
        /*
        if (activeWeapon != null&&!activeWeapon.isMeele){
            mousePosition = Input.mousePosition;           
            mousePosition = Camera.main.ScreenToWorldPoint(mousePosition);
            Quaternion rot = Quaternion.LookRotation(weaponSpriteTransform.position - mousePosition, Vector3.forward );
            weaponSpriteTransform.rotation = rot;  
            weaponSpriteTransform.eulerAngles = new Vector3(0, 0,weaponSpriteTransform.eulerAngles.z);
        }*/
        

        
    }
    void UserInput(){
        if(activeWeapon == null || WallCollision.IsTouchingLayers(1 << 7)){
            return;
        }

        // kalder på skyde metoden alt efter om våbnet er auto eller ej
        if (activeWeapon.isAuto && Input.GetButton("Fire1")){
            onShoot();
        }
        else if(Input.GetButtonDown("Fire1")){
            onShoot();
        }
        
 
 

        if(Input.GetButtonDown("Fire2")){
            ThrowWeapon();
        }

        // reload våben med hensyn til reload tid
        if(Input.GetKeyDown(KeyCode.R)){
            if(activeWeapon != null && !activeWeapon.isMeele && canShoot){
            canShoot = false;
            Invoke("canShootAgain", activeWeapon.reloadTime);
            updateAmmoUI();
            }
        }

    }


    // Skift våben
    public void ChangeWeapon(Weapon newWeapon){
        activeWeapon = newWeapon;
        updateSprite();
        StartCoroutine(AmmoListUpdate());
        canShoot = true;
    }

    IEnumerator AmmoListUpdate(){
        yield return new WaitForSeconds(0.2f);
        // våben ammo visngigng
        for(int i = 0; i < activeWeapon.startAmmo; i++){
        Image newAmmoImage = Instantiate(AmmoImageHolder, canvasTransform).GetComponent<Image>();
        RectTransform newAmmoRectTransform = newAmmoImage.rectTransform;
        newAmmoRectTransform.anchoredPosition = new Vector2(50 + (i * 50), 50);
        newAmmoRectTransform.SetParent(canvasTransform, false);
        newAmmoImage.sprite = activeWeapon.ammoSprite;
        ammoImagesList.Add(newAmmoImage);
        }
        updateAmmoUI();
    }

    void ThrowWeapon(){
        if (activeWeapon == null){
            return;
            
        }
        GameObject thrownWeaponObject = Instantiate(thrownWeaponPrefab, meleeHitBoxPos.position, meleeHitBoxPos.rotation);
        thrownWeapon thrownWeaponScript = thrownWeaponObject.GetComponent<thrownWeapon>();
        thrownWeaponScript.weapon = activeWeapon;
        thrownWeaponScript.updateSprite();

        thrownWeaponObject.GetComponent<Rigidbody2D>().AddForce(transform.up * throwForce, ForceMode2D.Impulse);

        for(int i = 0; i < ammoImagesList.Count; i++){
            Destroy((Image)ammoImagesList[i]);
        }
        ammoImagesList.Clear();
        activeWeapon = null;
        updateSprite();
        
    }

    private float lastShotTime = 0;
    private void onShoot(){
        if (activeWeapon == null){
            return;
        }
        if (Time.time - lastShotTime > activeWeapon.firerate && canShoot){
            lastShotTime = Time.time;
            activeWeapon.Shoot("Enemy");
            updateAmmoUI();
            if(activeWeapon.isMeele){
                switch(Random.Range(0, 2)){
                    case 0:
                        animator.Play("weaponSwing");

                        break;
                    case 1:
                        animator.Play("weaponSwing2");
                        break;
                }
            }

        }
        
    }

    private void updateAmmoUI(){
                Debug.Log(ammoImagesList.Count);

        for(int i = 0; i < ammoImagesList.Count; i++){
            if (i > activeWeapon.Ammo - 1){
                ammoImagesList[i].color = new Color(0.5f, 0.5f, 0.5f, 0.8f);
            }else{
                ammoImagesList[i].color = new Color(1, 1, 1, 1);
            }
        }
    }

    private void canShootAgain(){
        activeWeapon.Reload();
        updateAmmoUI();
        canShoot = true;
    }
}

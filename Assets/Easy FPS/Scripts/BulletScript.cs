using UnityEngine;
using System.Collections;
using Unity.Burst.CompilerServices;

public class BulletScript : MonoBehaviour {

	[Tooltip("Furthest distance bullet will look for target")]
	public float maxDistance = 1000000;
	RaycastHit hit;
	[Tooltip("Prefab of wall damange hit. The object needs 'LevelPart' tag to create decal on it.")]
	public GameObject decalHitWall;
    [Tooltip("Prefab of glass damange hit. The object needs 'LevelPart' tag to create decal on it.")]
    public GameObject decalHitGlass;
    [Tooltip("Prefab of concrete damange hit. The object needs 'LevelPart' tag to create decal on it.")]
    public GameObject decalHitConcrete;
    [Tooltip("Prefab of ground damange hit. The object needs 'LevelPart' tag to create decal on it.")]
    public GameObject decalHitGround;
    [Tooltip("Decal will need to be sligtly infront of the wall so it doesnt cause rendeing problems so for best feel put from 0.01-0.1.")]
	public float floatInfrontOfWall;
	[Tooltip("Blood prefab particle this bullet will create upoon hitting enemy")]
	public GameObject bloodEffect;
	//public GameObject decalHitBlood;
    [Tooltip("Put Weapon layer and Player layer to ignore bullet raycast.")]
	public LayerMask ignoreLayer;

	/*
	* Uppon bullet creation with this script attatched,
	* bullet creates a raycast which searches for corresponding tags.
	* If raycast finds somethig it will create a decal of corresponding tag.
	*/
	void Update () {

		if(Physics.Raycast(transform.position, transform.forward,out hit, maxDistance, ~ignoreLayer)){
			if(decalHitWall){
				if(hit.transform.tag == "LevelPart"){
					GameObject sled = Instantiate(decalHitWall, hit.point + hit.normal * floatInfrontOfWall, Quaternion.LookRotation(hit.normal));
                    sled.transform.localScale = Vector2.one * Random.Range(0.1f, 0.3f);

                    Destroy(gameObject);
				}
                if (hit.transform.tag == "Ground")
                {
                    GameObject sled = Instantiate(decalHitGround, hit.point + hit.normal * floatInfrontOfWall, Quaternion.LookRotation(hit.normal));
                    sled.transform.localScale = Vector2.one * Random.Range(0.1f, 0.3f);
                    Destroy(gameObject);
                }
                if (hit.transform.tag == "Glass")
                {
                    Instantiate(decalHitGlass, hit.point + hit.normal * floatInfrontOfWall, Quaternion.LookRotation(hit.normal));
                    Destroy(gameObject);
                }
                if (hit.transform.tag == "Concrete")
                {
                    Instantiate(decalHitConcrete, hit.point + hit.normal * floatInfrontOfWall, Quaternion.LookRotation(hit.normal));
                    Destroy(gameObject);
                }
                if (hit.transform.tag == "Dummie"){
                    //Instantiate(bloodEffect, hit.transform,  hit.point,  Quaternion.LookRotation(hit.normal));
                    //Instantiate(decalHitBlood, hit.point, Quaternion.LookRotation(hit.normal), hit.transform);
                    Instantiate(bloodEffect, hit.point, Quaternion.LookRotation(hit.normal), hit.transform);
                    BodyPart attackedPart = BodyPart.Body;  // Здесь будем использовать метод определения части тела

                    // Например, если вы хотите, чтобы части тела были определены случайно:
                    // attackedPart = (BodyPart)Random.Range(0, 4);  // от 0 до 3

                    hit.transform.gameObject.GetComponent<ZombieAI>().TakeDamage(10, attackedPart);
                    Destroy(gameObject, 0.01f);
                }
			}		
			Destroy(gameObject);
		}
		Destroy(gameObject, 0.1f);
	}

}

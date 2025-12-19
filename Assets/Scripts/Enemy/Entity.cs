using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity : MonoBehaviour
{
	[SerializeField] int totalHealth, currentHealth, lastHealth;

	public string eventTrigger; // variables used to control events, imported from Built To Scale
	public GameObject eventListener;
	// Start is called before the first frame update
	void Start()
	{
		currentHealth = totalHealth;
	}
	public void Heal(int amount) //  a simple health change. Die can be used to the same effect, but with the additional death check. todo (may not be necessary)
    {
		currentHealth += amount;
    }

	public void Damage(int amount)
	{
		currentHealth -= amount;
		if(currentHealth < 0)
		{
			Destroy(gameObject);
		}
	}
}

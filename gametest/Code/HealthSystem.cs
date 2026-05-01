using Sandbox;



public sealed class HealthSystem : Component
{
	[Property] public float MaxHealth { get; set; } = 100f;
	[Property] public float Health { get; set; }
	public float CurrentHealth { get; set; }

	protected override void OnStart()
	{
		CurrentHealth = MaxHealth;
		Health = CurrentHealth;
	}



	public void TakeDamage( float amount )
	{
		CurrentHealth -= amount;


		if ( CurrentHealth <= 0 )
			Die();
	}

	void Die()
	{

		Log.Info( "Dead" );
		GameObject.Destroy();

	}

}





using Sandbox;



public sealed class Puncharooni : Component
{
	
	[Property] public float Damage { get; set; } = 20f;
	[Property] public float Range { get; set; } = 80f;
	[Property] public float Cooldown { get; set; } = 0.45f;

	[Property] public CameraComponent Cam { get; set; }
	[Property] public SkinnedModelRenderer BodyRenderer { get; set; }

	
	

	TimeSince timeSincePunch;
	TimeSince timeSinceholdtype;

	bool holdtypeActive;

	protected override void OnStart()
	{
		if (IsProxy)
		{
			Cam.Destroy();
		}
		
	
	}


	protected override void OnUpdate()
	{

		if ( IsProxy )
			return;

		if ( Input.Pressed( "attack1" ) && timeSincePunch > Cooldown )
		{
			Punch();
			timeSincePunch = 0;
		}

		if ( holdtypeActive && timeSinceholdtype > 1f )
		{
			BodyRenderer.Set( "holdtype", 0 );
			holdtypeActive = false;

		}




	}





	 void Punch()
	{
		var start = Scene.Camera.WorldPosition;
		var end = start + Scene.Camera.WorldRotation.Forward * Range;

		var trace = Scene.Trace
			.Ray( start, end )
			.WithoutTags( "player" )
			.Run();

		bool didHit = trace.Hit;
		BodyRenderer.Set( "holdtype", 5 );
		BodyRenderer.Set( "b_attack",true);

		if ( didHit )
		{


			var health = trace.GameObject.Components.Get<HealthSystem>();
			health?.TakeDamage( Damage );
			
			
		}

		timeSinceholdtype = 0;
		holdtypeActive = true;

	}


}

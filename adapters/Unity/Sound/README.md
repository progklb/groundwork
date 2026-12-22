# Sound for Unity

```csharp
using Groundwork.Sound;
using Groundwork.Sound.Unity;

[SerializeField] SynthRecipe pop = new SynthRecipe();

void Start() => GetComponent<AudioSource>().PlayOneShot(pop.ToClip("Pop"));
```

Recipes can be edited in the Inspector, with the headings and tooltips written on their fields in Groundwork.Sound.

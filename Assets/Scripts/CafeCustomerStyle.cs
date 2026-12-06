using System.Collections.Generic;
using UnityEngine;
namespace AnythingElse
{
    // Reuse the supplied model with distinct clothing/hair palettes. No source assets are edited.
    public sealed class CafeCustomerStyle : MonoBehaviour
    {
        readonly Dictionary<Renderer,Material[]> originals = new Dictionary<Renderer,Material[]>();
        readonly List<Material> variants = new List<Material>();
        void Awake()
        {
            foreach(var r in GetComponentsInChildren<Renderer>())originals[r]=r.sharedMaterials;
        }
        public void Apply(CustomerProfile profile)
        {
            foreach(var r in originals.Keys)if(r!=null)r.sharedMaterials=originals[r];
            foreach(var mat in variants)Destroy(mat);variants.Clear();
            ColorUtility.TryParseHtmlString("#"+profile.Shirt,out var shirt);
            ColorUtility.TryParseHtmlString("#"+profile.Hair,out var hair);
            var cache=new Dictionary<Material,Material>();
            foreach(var pair in originals)
            {
                if(pair.Key==null)continue;
                bool clothing=pair.Key.name.Contains("Shirt") || pair.Key.name.StartsWith("Fitted sleeve") || pair.Key.name.StartsWith("Fitted shoulder");
                bool hairstyle=pair.Key.name.Contains("Hair");
                if(!clothing && !hairstyle)continue;
                var materials=(Material[])pair.Value.Clone();
                for(int i=0;i<materials.Length;i++)
                {
                    var original=materials[i];if(original==null)continue;
                    // Metal buttons and facial skin retain their original materials.
                    if(clothing && (original.name.Contains("Button") || pair.Key.name.Contains("Button")))continue;
                    if(!cache.TryGetValue(original,out var variant))
                    { variant=new Material(original);variant.color=hairstyle?hair:shirt;cache.Add(original,variant);variants.Add(variant); }
                    materials[i]=variant;
                }
                pair.Key.sharedMaterials=materials;
            }
        }
        void OnDestroy(){foreach(var mat in variants)Destroy(mat);}
    }
}

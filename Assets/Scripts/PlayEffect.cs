using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayEffect : Singleton<PlayEffect>
{
    [SerializeField] private ParticleSystem parBuildDone;
    [SerializeField] private ParticleSystem parGetItemDone;

    private List<ParticleSystem> _listParBuildDone = new();
    private List<ParticleSystem> _listParGetItemDone = new();

    public void PlayBuildDone(Vector3 pos)
    {
        var par = GetEffBuildDone();
        par.gameObject.transform.position = pos;
        par.gameObject.SetActive(true);
        par.Play();
    }

    private ParticleSystem GetEffBuildDone()
    {
        var x = _listParBuildDone.FirstOrDefault(x => !x.gameObject.activeSelf);

        if (x == null || x == default)
        {
            x = Instantiate(parBuildDone, gameObject.transform);
            _listParBuildDone.Add(x);
        }

        x.transform.localScale = Vector3.one * .3f;
        x.gameObject.SetActive(false);

        return x;
    }

    public void PlayGetItemDone(Vector3 pos)
    {
        var par = GetEffGetItemDone();
        par.gameObject.transform.position = pos;
        par.gameObject.SetActive(true);
        par.Play();
    }

    private ParticleSystem GetEffGetItemDone()
    {
        var x = _listParGetItemDone.FirstOrDefault(x => !x.gameObject.activeSelf);

        if (x == null || x == default)
        {
            x = Instantiate(parGetItemDone, gameObject.transform);
            _listParGetItemDone.Add(x);
        }

        x.transform.localScale = new Vector3(.6f, .6f, 1f);
        x.gameObject.SetActive(false);

        return x;
    }
}

using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{

    [SerializeField] private List<Enemy> allEnemies = new List<Enemy>();

    [SerializeField] private Enemy[] possibleEnemyPrefb;

    [SerializeField] private Transform[] possibleSpawnPoints;


    [SerializeField] private PickUp[] PickUpPrefb;

    [SerializeField] private float SpawnChance;

    private int currentScore;

    [SerializeField] private GameObject NukeUI;

    [SerializeField] private AudioSource Music;
    [SerializeField] private AudioSource GameOverSound;



    private void SpawnRdmPickUp(Vector2 position)
    {
        int rdmIndex = Random.Range(0, PickUpPrefb.Length);
        PickUp rdmPickUp = PickUpPrefb[rdmIndex];
        Instantiate(rdmPickUp, position, Quaternion.identity);
    }

    private void Start()
    {
        StartCoroutine(SpawnEnemy());

    }

    private IEnumerator SpawnEnemy()
    {
        while (true)
        {
            yield return new WaitForSeconds(3);


            int randomEnemyIndex = Random.Range(0, possibleEnemyPrefb.Length);

            Enemy newClonedEnemy = Instantiate(possibleEnemyPrefb[randomEnemyIndex]);

            allEnemies.Add(newClonedEnemy);


            int randomSpawnindex = Random.Range(0, possibleSpawnPoints.Length);

            Transform randomTransform = possibleSpawnPoints[randomSpawnindex];


            newClonedEnemy.transform.position = randomTransform.position;
        }



    }

    public void RemoveEnemyFromList(Enemy toRemove)
    {

        allEnemies.Remove(toRemove);
        currentScore += 10;

        if (Random.Range(0, 100) < SpawnChance)
        {
            SpawnRdmPickUp(toRemove.transform.position);
        }
    }

    public int GetCurrentScore()
    {
        return currentScore;
    }

    public void RegisterHiScore()
    {
        if (currentScore > PlayerPrefs.GetInt("HiScore"))
        {
            PlayerPrefs.SetInt("HiScore", currentScore);

        }
    }

    public void ClearAllEnemies()
    {
        foreach (Enemy enemy in allEnemies)
        {
            if (enemy != null)
            {
                Destroy(enemy.gameObject);
            }

        }

        StopAllCoroutines();
        allEnemies.Clear();

        //UI needs to be turned OFF to ensure the visual and sounds are not seen and heard in gameover screen
        NukeUI.SetActive(false);

        //Music needs to stop and play game over sound
        AudioChange();

    }

    public void NUKE()
    {
        foreach (Enemy enemy in allEnemies)
        {
            if (enemy != null)
            {
                Destroy(enemy.gameObject);
            }
        }
    }

    public void AudioChange()
    {
        Music.gameObject.SetActive(false);
        GameOverSound.gameObject.SetActive(true);
    }

    /*
playerChara = FindAnyObjectByType<Player>();

sword = new MeleeWpn();
rifle = new RangedWpn();

playerChara.ChangeWpn(sword);
*/

    /*
      if (Input.GetKeyDown(KeyCode.Alpha1))
      {
          playerChara.ChangeWpn(sword);
      }
      else if (Input.GetKeyDown(KeyCode.Alpha2))
      {
          playerChara.ChangeWpn(rifle);
      }
     */
}

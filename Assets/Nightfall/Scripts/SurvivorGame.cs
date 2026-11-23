using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Nightfall
{
    public class SurvivorGame : MonoBehaviour
    {
        public static SurvivorGame Instance;
        public SurvivorActor player;
        public GameObject[] enemyModels;
        public GameObject chestModel;
        public Material projectileMaterial, pickupMaterial, ringMaterial;
        public List<SurvivorEnemy> enemies = new List<SurvivorEnemy>();
        public List<SurvivorPickup> pickups = new List<SurvivorPickup>();
        public enum Phase { Welcome, Running, Paused, Upgrade, Won, Lost }
        public Phase phase;
        public bool IsRunning => phase == Phase.Running;
        public int level = 1, xp, kills, shots, upgrades, pendingLevels;
        public int RequiredXP => 6 + (level - 1) * 5;
        public float elapsed, duration = 300, magnet = 3, attackDamage = 24, attackInterval = .65f;
        public float Flash;
        public string Toast = "";
        public int bolts = 1, auraLevel;
        float spawnClock, shotClock, auraClock, chestClock = 30;
        bool bossSpawned;
        Transform aura;
        public int[] choices = new int[3];
        public static readonly string[] UpgradeNames = { "CRIMSON BOLT", "RAPID CAST", "FORKED SPELL", "SWIFT STEP", "SOUL MAGNET", "BLOOD WARD", "RESTORATION" };
        public static readonly string[] UpgradeDescriptions = { "+30% bolt damage", "Cast 15% faster", "+1 projectile each cast", "+12% movement speed", "+1.5m pickup radius", "Unlock / strengthen orbiting blades", "+20 max health & heal 40" };
        void Awake() { Instance = this; Time.timeScale = 1; Application.targetFrameRate = 60; }
        void OnEnable() { Instance = this; }
        void Update()
        {
            var k = Keyboard.current;
            if (k != null) {
                if (k.enterKey.wasPressedThisFrame && phase == Phase.Welcome) StartRun();
                if (k.escapeKey.wasPressedThisFrame) TogglePause();
                if (phase == Phase.Upgrade) {
                    if (k.digit1Key.wasPressedThisFrame) Choose(0);
                    else if (k.digit2Key.wasPressedThisFrame) Choose(1);
                    else if (k.digit3Key.wasPressedThisFrame) Choose(2);
                }
                if (k.rKey.wasPressedThisFrame && (phase == Phase.Won || phase == Phase.Lost)) Restart();
            }
            if (!IsRunning) return;
            elapsed += Time.deltaTime;
            Flash = Mathf.Max(0, Flash - Time.deltaTime);
            spawnClock -= Time.deltaTime; shotClock -= Time.deltaTime; chestClock -= Time.deltaTime;
            if (spawnClock <= 0 && elapsed < duration) {
                int count = 1 + Mathf.FloorToInt(elapsed / 70);
                for (int i = 0; i < count && enemies.Count < 85; i++) SpawnEnemy(Random.Range(0, Mathf.Min(3, 1 + (int)(elapsed / 40))));
                spawnClock = Mathf.Max(.38f, 1.1f - elapsed * .002f);
            }
            if (elapsed >= duration && !bossSpawned) { bossSpawned = true; SpawnEnemy(2, true); Toast = "THE NIGHT LORD HAS ARRIVED"; }
            if (shotClock <= 0) { Fire(); shotClock = attackInterval; }
            if (chestClock <= 0) { DropChest(); chestClock = 35; }
            if (auraLevel > 0) {
                if (!aura) {
                    var root = new GameObject("Blood ward"); aura = root.transform;
                    for (int i = 0; i < 3; i++) { var blade = Shape(PrimitiveType.Cube, "Orbit blade", ringMaterial, aura); blade.transform.localPosition = Quaternion.Euler(0, i * 120, 0) * Vector3.forward * 2.6f; blade.transform.localScale = new Vector3(.15f, .15f, .9f); blade.transform.localRotation = Quaternion.Euler(0, i * 120, 0); }
                }
                aura.position = player.transform.position + Vector3.up;
                aura.Rotate(0, Time.deltaTime * 150, 0);
                auraClock -= Time.deltaTime;
                if (auraClock <= 0) {
                    for (int i = enemies.Count - 1; i >= 0; i--) if (Vector3.Distance(enemies[i].transform.position, player.transform.position) < 3.1f) enemies[i].Hit(10 * auraLevel);
                    auraClock = .5f;
                }
            }
        }
        public void StartRun() { phase = Phase.Running; Time.timeScale = 1; }
        public void TogglePause() { if (phase == Phase.Running) { phase = Phase.Paused; Time.timeScale = 0; } else if (phase == Phase.Paused) StartRun(); }
        public void End(bool won) { phase = won ? Phase.Won : Phase.Lost; Time.timeScale = 0; }
        public void Restart() { Time.timeScale = 1; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
        void OnDestroy() { Time.timeScale = 1; if (Instance == this) Instance = null; }
        public SurvivorEnemy SpawnEnemy(int type, bool boss = false)
        {
            float angle = Random.Range(0, Mathf.PI * 2);
            Vector3 pos = player.transform.position + new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * 19;
            GameObject go = new GameObject(boss ? "Night Lord" : "Night creature");
            go.transform.position = pos;
            var visual = Instantiate(enemyModels[type % enemyModels.Length], go.transform);
            if (boss) visual.transform.localScale *= 2;
            var e = go.AddComponent<SurvivorEnemy>();
            e.boss = boss; e.health = boss ? 1000 : 30 + type * 22 + elapsed * .13f;
            e.speed = boss ? 2.3f : 2.1f + type * .6f + elapsed * .002f;
            e.damage = boss ? 30 : 10 + type * 4; e.experience = boss ? 50 : 2 + type;
            enemies.Add(e);
            return e;
        }
        public void Fire()
        {
            if (enemies.Count == 0) return;
            var ordered = new List<SurvivorEnemy>(enemies);
            ordered.Sort((a,b) => (a.transform.position - player.transform.position).sqrMagnitude.CompareTo((b.transform.position - player.transform.position).sqrMagnitude));
            for (int i = 0; i < bolts; i++) {
                var target = ordered[i % ordered.Count];
                Vector3 dir = target.transform.position - player.transform.position; dir.y = 0;
                if (dir.sqrMagnitude < .001f) dir = player.transform.forward;
                var go = Shape(PrimitiveType.Sphere, "Crimson bolt", projectileMaterial, null);
                go.transform.position = player.transform.position + Vector3.up;
                go.transform.localScale = Vector3.one * .27f;
                var projectile = go.AddComponent<SurvivorProjectile>(); projectile.direction = dir.normalized; projectile.damage = attackDamage;
                var trail = go.AddComponent<TrailRenderer>(); trail.sharedMaterial = projectileMaterial; trail.time = .16f; trail.startWidth = .2f; trail.endWidth = 0;
                shots++;
            }
        }
        public static GameObject Shape(PrimitiveType type, string name, Material material, Transform parent)
        {
            var go = GameObject.CreatePrimitive(type); go.name = name; go.transform.SetParent(parent, false);
            var collider = go.GetComponent<Collider>(); if (collider) collider.enabled = false;
            go.GetComponent<Renderer>().sharedMaterial = material;
            return go;
        }
        public SurvivorPickup Drop(Vector3 pos, int value)
        {
            var go = Shape(PrimitiveType.Sphere, "Soul crystal", pickupMaterial, null);
            go.transform.position = pos + Vector3.up * .35f; go.transform.localScale = new Vector3(.25f,.4f,.25f);
            var pickup = go.AddComponent<SurvivorPickup>(); pickup.value = value; pickups.Add(pickup); return pickup;
        }
        void DropChest()
        {
            var go = new GameObject("Relic chest");
            Vector2 p = Random.insideUnitCircle.normalized * 7;
            go.transform.position = player.transform.position + new Vector3(p.x, 0, p.y);
            Instantiate(chestModel, go.transform);
            var pickup = go.AddComponent<SurvivorPickup>(); pickup.chest = true; pickups.Add(pickup);
        }
        public void AddExperience(int amount)
        {
            xp += amount;
            while (xp >= RequiredXP) { xp -= RequiredXP; level++; pendingLevels++; }
            if (pendingLevels > 0 && phase == Phase.Running) OfferUpgrade();
        }
        void OfferUpgrade()
        {
            phase = Phase.Upgrade; Time.timeScale = 0;
            var pool = new List<int>();
            for (int i = 0; i < UpgradeNames.Length; i++) if (i != 2 || bolts < 5) pool.Add(i);
            for (int i = 0; i < 3; i++) { int index = Random.Range(0, pool.Count); choices[i] = pool[index]; pool.RemoveAt(index); }
        }
        public void Choose(int index)
        {
            if (phase != Phase.Upgrade || index < 0 || index > 2) return;
            switch (choices[index]) {
                case 0: attackDamage *= 1.3f; break;
                case 1: attackInterval = Mathf.Max(.12f, attackInterval * .85f); break;
                case 2: bolts = Mathf.Min(5, bolts + 1); break;
                case 3: player.speed *= 1.12f; break;
                case 4: magnet += 1.5f; break;
                case 5: auraLevel++; break;
                case 6: player.maxHealth += 20; player.Heal(40); break;
            }
            upgrades++; pendingLevels--;
            if (pendingLevels > 0) OfferUpgrade(); else StartRun();
        }
    }
}

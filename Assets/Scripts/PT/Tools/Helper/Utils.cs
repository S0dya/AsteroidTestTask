using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace PT.Tools.Helper
{
    public enum DirectionEnum { Left, Right, Down, Up }

    public static class Utils
    {
        #region Important

        public static void SetActive(this Component m, bool active)
        {
            if (m && m.gameObject) m.gameObject.SetActive(active);
        }
    
        public static void SetActive(this GameObject[] objects, bool active)
        {
            foreach (var obj in objects) obj.SetActive(active);
        }

        #endregion
        #region Random 
        public static float GetRandomValue(this Vector2 minMax) =>
            minMax.x > minMax.y? Random.Range(minMax.y, minMax.x) : Random.Range(minMax.x, minMax.y);
        public static int GetRandomValue(this Vector2Int minMax) =>
            minMax.x > minMax.y? Random.Range(minMax.y, minMax.x) : Random.Range(minMax.x, minMax.y);
        public static float GetRandomValue(float min, float max) => Random.Range(min, max);
        public static int GetRandomValueInt(int min, int max) => Random.Range(min, max);
        public static int GetRandomValueTo(int max) => Random.Range(0, max);
        public static float GetRandomNext(float max) => Random.Range(0, max);
        public static int GetRandomNextInt(int max) => Random.Range(0, max);
        public static T GetRandomEnum<T>() where T : Enum
        {
            var values = Enum.GetValues(typeof(T));
            return (T)values.GetValue(GetRandomNextInt(values.Length));
        }
        public static T GetRandomElement<T>(this IList<T> elements) => elements[GetRandomNextInt(elements.Count)];
        public static T GetRandomElement<T>(this T[] elements) => elements[GetRandomNextInt(elements.Length)];
        public static T GetRandomElement<T>(this List<T> elements) => elements[GetRandomNextInt(elements.Count)];
        public static Vector3 GetRandomDirection()
        {
            var result = new Vector3(GetRandomValue(new Vector2(-1, 1)), GetRandomValue(new Vector2(-1, 1)), GetRandomValue(new Vector2(-1, 1)));

            return result.normalized;
        }
        public static Vector3 GetRandomBetweenVectors(Vector3 min, Vector3 max)
        {
            return new(GetRandomValue(min.x, max.x), GetRandomValue(min.y, max.y), GetRandomValue(min.z, max.z));
        }
        public static Vector2 GetRandomVector(float value) => new(GetRandomValue(-value, value), GetRandomValue(-value, value));
        
        public static T PickByWeight<T>(List<(T item, float weight)> weightedList)
        {
            float total = 0f;
            foreach (var w in weightedList) total += w.weight;

            float rand = GetRandomNext(total);
            float cumulative = 0f;
            foreach (var (item, weight) in weightedList)
            {
                cumulative += weight;
                if (rand <= cumulative) return item;
            }

            return default;
        }

        #endregion
        #region Extentions

        public static void DestroyAllChildren(this Transform transform, params Transform[] exclusions)
        {
            transform.GetChildren().Where(child => exclusions.Contains(child) == false).ToList().ForEach(child => GameObject.Destroy(child.gameObject));
        }

        #region Unity hierarchy utils
        
        public static T GetOrAddComponent<T>(this GameObject gameObject) where T : Component
        {
            if (!gameObject) return null;

            var t = gameObject.GetComponent<T>();
            if (!t) t = gameObject.AddComponent<T>();
            return t;
        }

        public static List<Transform> GetChildren(this Transform t)
        {
            var r = new List<Transform>();
            for (var i = 0; i < t.childCount; i++) r.Add(t.GetChild(i));
            return r;
        }

        public static void ForeachChildrenRecursively(this Transform t, Action<Transform> action)
        {
            if (t == null) return;
            action(t);
            for (var i = 0; i < t.childCount; i++)
                t.GetChild(i).ForeachChildrenRecursively(action);
        }

        #endregion

        #region UI
    
        public static void Show(this CanvasGroup canvasGroup)
        {
            canvasGroup.alpha = 1;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }
        public static void Hide(this CanvasGroup canvasGroup)
        {
            canvasGroup.alpha = 0;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
    
        #endregion
        #endregion

        #region Formating
        
        public static string DictToString<TKey, TValue>(Dictionary<TKey, TValue> dict)
        {
            if (dict == null || dict.Count == 0) return "{}";
            return "{ " + string.Join(", ", dict.Select(kvp => $"{kvp.Key}:{kvp.Value}")) + " }";
        }

        #endregion
    }
}
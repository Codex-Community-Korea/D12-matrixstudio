using System;
using UnityEngine;

namespace PantyPanic
{
    // 한 판의 Stats와 별개로, 확정된 공연 결과 다섯 항목만 한 키에 저장한다.
    [Serializable]
    internal sealed class LocalRecords
    {
        const string Key = "PantyPanic.Records.v1";
        [SerializeField] int bestScore, mostGrazes, plays, clears;
        [SerializeField] string bestGrade;

        public int BestScore => bestScore;
        public string BestGrade => plays > 0 ? bestGrade : "-";
        public int MostGrazes => mostGrazes;
        public int Plays => plays;
        public int Clears => clears;

        // 성적표에는 이번 판을 반영하기 직전의 최고점을 표시한다. 다음 실행에는 필요 없다.
        public int PreviousBest { get; private set; }
        public bool NewRecord { get; private set; }

        public static LocalRecords Load()
        {
            string json = PlayerPrefs.GetString(Key, "");
            if (string.IsNullOrEmpty(json)) return new LocalRecords();
            try
            {
                var saved = JsonUtility.FromJson<LocalRecords>(json);
                if (saved != null && saved.plays > 0 && saved.clears >= 0 && saved.clears <= saved.plays &&
                    saved.bestScore >= 0 && saved.mostGrazes >= 0 &&
                    saved.bestGrade is "S" or "A" or "B" or "C" or "D" or "F")
                    return saved;
            }
            catch (ArgumentException) { /* 손상된 JSON도 첫 실행과 같은 화면을 사용한다. */ }
            Debug.LogWarning("Could not read local records. Starting with empty records.");
            return new LocalRecords();
        }

        public void Record(PerformanceStats stats, bool cleared)
        {
            PreviousBest = bestScore;
            NewRecord = stats.FinalScore > bestScore;
            if (plays == 0 || NewRecord)
            {
                bestScore = stats.FinalScore;
                bestGrade = stats.Grade;
            }
            mostGrazes = Math.Max(mostGrazes, stats.Grazes);
            // 유효한 최댓값이 음수로 넘쳐 다음 로드에서 기록 전체가 폐기되지 않게 한다.
            if (plays < int.MaxValue) plays++;
            if (cleared && clears < int.MaxValue) clears++;
            try
            {
                PlayerPrefs.SetString(Key, JsonUtility.ToJson(this));
                PlayerPrefs.Save();
            }
            catch (PlayerPrefsException)
            {
                Debug.LogWarning("Could not save local records. The current session will keep the totals.");
            }
        }
    }
}

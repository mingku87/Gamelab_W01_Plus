using System.Collections.Generic;
using UnityEngine;

public enum StageType
{
    BasicRoom,
    PlatformRoom,
    MovingPlatformRoom,
    MathRoom,
    MathMirrorRoom,
    RockRoom,
    MirrorRoom,
    Default,
    ReverseRoom
}

public static class GameConstant
{
    public static string playerTag = "Player";
    public static string groundTag = "Ground";

    public const float playerSpeed = 6f;
    public const int maxJumpCount = 1;
    public const float playerJumpForce = 12f;
    public const float playerGravityMultiplier = 2f;
    public const float playerFallMultiplier = 4f;

    public const string setOnTrigger = "On";
    public const string setOffTrigger = "Off";
    public const string resetTrigger = "Reset";

    public static Dictionary<Difficulty, float> rockSpawnTime = new() {
        { Difficulty.Hard, 1.5f }, { Difficulty.Normal, 2.0f }, { Difficulty.Easy, 3.0f }
    };

    public static Dictionary<Difficulty, float> flowFlatformScale = new() {
        { Difficulty.Hard, 0.5f }, { Difficulty.Normal, 0.9f }, { Difficulty.Easy, 1.5f }
    };

    public static Dictionary<Difficulty, float> mirrorFlatformScale = new() {
        { Difficulty.Hard, 0.8f }, { Difficulty.Normal, 1.2f }, { Difficulty.Easy, 1.6f }
    };

    public static Dictionary<int, float> flowFlatformSpeed = new() {
        {0, 0.5f}, {1, 1.0f},  {2, 0.75f}, {3, 1.5f}
    };

    public static Dictionary<Difficulty, float> flowLimitSpeed = new() {
        { Difficulty.Hard,3.0f}, { Difficulty.Normal, 0.5f}, { Difficulty.Easy, 0.2f},
    };

    public static Dictionary<Difficulty, float> flatformDestroyTime = new() {
        { Difficulty.Hard, 1.2f}, { Difficulty.Normal, 1.8f}, { Difficulty.Easy, 3.0f},
    };

    public static Dictionary<Difficulty, List<(string, (int, List<int>))>> mathQuestions = new()
    {
        { Difficulty.Hard, new(){
            ("23 + 57", (80, new(){70, 90, 81, 85, 87, 77})),
            ("17 + 59", (76, new(){66, 86, 74, 75, 77, 78, 67})),
            ("76 + 28", (104, new(){94, 114, 102, 103, 105, 106})),
            ("75 - 39", (36, new(){35, 37, 38, 26, 46})),
            ("42 - 13", (29, new(){19, 39, 27, 28, 30, 31})),
            ("15 - 71", (-56, new(){-46, -66, -54, -55, -57})),
            ("13 x 4", (52, new(){42, 62, 12, 54})),
            ("5 x 12", (60, new(){50, 70, 17, 27, 80})),
            ("23 x 6", (138, new(){128, 148, 135, 136})),
            ("91 ÷ 7", (13, new(){11, 12, 14, 15})),
            ("72 ÷ 3", (24, new(){42, 14, 34, 20, 23, 25})),
            ("68 ÷ 4", (17, new(){7, 27, 16, 18, 19})),
        } },
        { Difficulty.Normal, new(){
            ("11 + 13", (24, new(){22, 25, 26, 23})),
            ("9 + 6", (15, new(){14, 16, 12, 19})),
            ("7 + 8", (15, new(){14, 16, 13, 18})),
            ("15 - 7", (8, new(){6, 9, 22, 12, 10})),
            ("12 - 4", (8, new(){7, 9, 10, 6})),
            ("18 - 9", (9, new(){8, 10, 12, 7})),
            ("2 x 3", (6, new(){5, 9})),
            ("4 x 5", (20, new(){15, 25, 18, 22})),
            ("3 x 9", (27, new(){21, 24, 30, 18})),
            ("36 ÷ 6", (6, new(){5, 7, 8, 9})),
            ("45 ÷ 9", (5, new(){4, 6, 7, 9})),
            ("35 ÷ 5", (7, new(){4, 5, 6, 9})),
        } },
        { Difficulty.Easy, new(){
            ("1 + 1", (2, new(){0, 1, 3, 4})),
            ("0 + 1", (1, new(){0, 2, 3, 4})),
            ("2 + 2", (4, new(){2, 3, 5, 6})),
            ("1 - 1", (0, new(){-1, 1, 2})),
            ("1 x 1", (1, new(){0, 2, 3, 4})),
            ("1 ÷ 1", (1, new(){0, 2})),
        } },
    };

    public static Dictionary<Difficulty, List<(string, (int, List<int>))>> mathMirrorQuestions = new()
    {
        { Difficulty.Hard, new(){
            ("27 + 35", (29, new(){62, 92, 26, 96, 69, 59, 92})),
            ("77 + 9", (98, new(){86, 89, 68, 88, 69, 96})),
            ("13 + 43", (95, new(){59, 92, 29, 65, 56, 66})),
            ("54 - 36", (81, new(){18, 11, 88, 16, 91})),
            ("58 - 7", (15, new(){51, 16, 91, 61})),
            ("33 - 4", (62, new(){29, 26, 92, 22, 55})),
            ("11 x 6", (99, new(){66, 69, 96, 55, 22})),
            ("2 x 3", (9, new(){6, 5, 2, 8})),
            ("9 x 9", (18, new(){81, 66, 99})),
            ("54 ÷ 9", (9, new(){6, 25, 22, 55, 8})),
            ("55 ÷ 11", (5, new(){2, 25, 52, 11})),
            ("81 ÷ 9", (6, new(){9, 18, 2, 5})),
        } },
        { Difficulty.Normal, new(){
            ("5 + 7", (21, new(){12, 11, 22})),
            ("6 + 9", (51, new(){15, 18, 81, 6})),
            ("2 + 4", (9, new(){6, 2, 5, 8})),
            ("25 - 7", (81, new(){18, 8, 11, 21, 12})),
            ("16 - 8", (8, new(){6, 9})),
            ("20 - 11", (6, new(){9, 11, 12})),
            ("3 x 3", (6, new(){5, 9})),
            ("5 x 5", (52, new(){25, 22, 55})),
            ("4 x 4", (91, new(){16, 8, 61, 19})),
            ("33 ÷ 3", (11, new(){12, 21, 1, 29})),
            ("6 ÷ 3", (2, new(){5, 6, 9})),
            ("54 ÷ 6", (6, new(){9, 66, 8})),
        } },
        { Difficulty.Easy, new(){
            ("1 + 1", (2, new(){0, 1, 5})),
            ("0 + 1", (1, new(){0, 2})),
            ("2 + 0", (2, new(){0, 1, 5})),
            ("1 - 1", (0, new(){1, 2})),
            ("1 x 1", (1, new(){0, 2, 5})),
            ("1 ÷ 1", (1, new(){0, 2, 5})),
        } },
    };

    public const int startSpikeTrapStage = 1;
    public const int hiddenSpikeStage = 5;
    public const int playerJumpLimitCount = 10;

    public static Dictionary<int, StageType> stageNum = new() {
        {0, StageType.BasicRoom},
        {1, StageType.PlatformRoom},
        {2, StageType.MovingPlatformRoom},
        {3, StageType.MathRoom},
        {4, StageType.MathMirrorRoom},
        {5, StageType.RockRoom},
        {6, StageType.MirrorRoom},
        {7, StageType.ReverseRoom},
    };

    public static List<string> startGameMsg = new() {
        "새로운 도전자인가.",
        "나는 사막의 신, 세트.",
        "이곳은 나의 시련이다.",
        "나아갈 준비가 되었는가?",
        "E를 눌러 문을 열어라."
    };

    public static List<string> clearGameMsg = new() {
        "전혀 기대하지 않았는데...",
        "결국 해내다니, 놀랍군.",
        "엔딩은 없다. 뭘 기대한거지?",
        "그럼 하찮은 성취를 만끽하기를."
    };

    public static Dictionary<StageType, string> startMsg = new() {
        {StageType.BasicRoom, "첫번째 시련, 기본의 방이다."},
        {StageType.PlatformRoom, "두번째 시련, 유리의 방이다."},
        {StageType.MovingPlatformRoom, "세번째 시련, 속도의 방이다."},
        {StageType.MathRoom, "네번째 시련, 지력의 방이다."},
        {StageType.MathMirrorRoom, "다섯번째 시련, 역행의 방이다."},
        {StageType.RockRoom, "여섯번째 시련, 돌의 방이다."},
        {StageType.MirrorRoom, "일곱번째 시련, 거울의 방이다."},
        {StageType.ReverseRoom, "여덟번째 시련, 반전의 방이다."},
    };

    public static Dictionary<StageType, string> hintMsg = new() {
        {StageType.BasicRoom, "레버를 당겨라."},
        {StageType.PlatformRoom, "발판을 올려라."},
        {StageType.MovingPlatformRoom, "속도에 주의해라."},
        {StageType.MathRoom, "문 주변을 관찰해라."},
        {StageType.MathMirrorRoom, "반대로 생각해라."},
        {StageType.RockRoom, "버튼을 찾아라."},
        {StageType.MirrorRoom, "옆을 살펴봐라."},
        {StageType.ReverseRoom, "문 위의 글자를 기억하나?"},
    };

    public static List<string> openDoorMsg = new() {
        "문이 열렸군.",
        "문이 열렸다.",
        "앞으로 나아가라.",
        "드디어 열렸군.",
        "봉인이 풀렸다.",
        "잠금 해제.",
    };

    public static List<string> deadMsg = new() {
        "분발해라.",
        "노력하도록.",
        "또 죽은건가.",
        "실망스럽군.",
        "일어나라.",
        "일부러 그러는 건가?",
        "꼴이 좋군.",
        "아직 끝나지 않았다.",
        "고통은 순간일 뿐.",
        "이게 본실력인가?",
        "죽음을 두려워마라.",
        "정신 차려라.",
        "처참하군.",
        "다시 나아가라.",
        "죽음은 순환의 일부.",
        "운명을 거슬러라.",
        "변명은 없나?",
        "무력하군.",
        "나약한 존재여.",
        "답답하구나.",
        "하하.",
        "즐겁군.",
        "눈은 장식인가?"
    };

    public static Dictionary<Difficulty, List<string>> diffMsg = new() {
        { Difficulty.Normal, new() {
            "자비를 베풀어주마.",
            "조금 도와주마.",
            "슬슬 지겹군.",
            "눈물겹군." } },
        { Difficulty.Easy, new() {
            "한심하군.",
            "...할 말이 없군.",
            "벌레같은 녀석.",
            "이대로는 끝도 없겠군." } },
    };

    public static List<string> changeDiffMsg = new() {
        "굴복했구나.",
        "그럴 줄 알고 있었다.",
        "하하하하하하하하!",
        "수치도 없군.",
        "겁쟁이.",
    };

    public static List<string> stageClearMsg = new() {
        "한 건 했군.",
        "제법이군.",
        "아직 갈 길이 멀다.",
        "용케 통과했군.",
        "기뻐하긴 이르다.",
        "우쭐대지 마라.",
        "계속 달려라.",
        "운이 좋았군.",
        "안심하지 마라.",
        "이 정도는 누구나 한다.",
        "과분한 성취군.",
        "이 정도로 만족하나?",
        "여기까지 올 줄이야.",
        "어디까지 갈 수 있을까."
    };

    public const int hintResetCount = 4;
    public const int diffNormalResetCount = 7;
    public const int diffEasyResetCount = 15;

    public static bool isPlayer(Collider other) => other.CompareTag("Player");
}
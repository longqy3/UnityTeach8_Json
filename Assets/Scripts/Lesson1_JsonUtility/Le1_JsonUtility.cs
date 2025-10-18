using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor.Playables;
using UnityEngine;

public class Le1_JsonUtility : MonoBehaviour
{
    void Start()
    {
        //  1.存储字符串到指定路劲文件
        //  参数一是文件名,这里不能创建文件夹只能是文件
        //  参数二是文件的字符串内容
        File.WriteAllText(Application.persistentDataPath + "Test.json", "才开始学习的");
        Debug.Log(Application.persistentDataPath);

        //  2.从指定文件中读取字符串,返回值就是文件内容
        File.ReadAllText("路径名");


        //  转Json文件的方法:把类对象转成文件的字符串格式,再用上面的方法将字符串存到Json文件里
        string s = JsonUtility.ToJson(1);
        File.WriteAllText(Application.persistentDataPath + "Test2.json", s);

        //注意：
        //1.float序列化时看起来会有一些误差
        //2.自定义类需要加上序列化特性  [System.Serializable]
        //3.想要序列化私有变量 需要加上特性  [SerializeField]
        //4.Jsonutility不支持字典
        //5.JsonUtlity存储null对象不会是null而是默认值的数据

        //  反序列化:将Json文件内容转成字符串存储到变量中
        string jsonStr = File.ReadAllText(Application.persistentDataPath + "Test2.json");
        //  用这个有泛型的方法可以直接一步到位
        string st = JsonUtility.FromJson<string>(jsonStr);

        //  注意:
        //  如果Json中数据少了,读取到内存中类对象时不会报错
        //  JsonUtility无法直接读取数据集合,必须在外层包裹成对象,然后内部也需要新包裹一个对象变量
        //  文本格式必须是UTF-8,其他的都会报错
    }

    void Update()
    {
        
    }
}

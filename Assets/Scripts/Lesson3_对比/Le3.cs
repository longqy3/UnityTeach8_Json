using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test
{
    public int i;
    public float f;
    public Dictionary<string, int> dic;
}
public class Le3 : MonoBehaviour
{
    void Start()
    {
        //  JsonUtility和LitJson相同点
        //  1.都是用于Json的序列化和反序列化
        //  2.只能用UTF-8的编码格式
        //  3.都是通过静态类进行方法调用

        //  不同点
        //  1.Jsonutlity是unity自带，LitJson是第三方需要引用命名空间
        //  2.JsonUtlity使用时自定义类需要加特性，LitJson不需要
        //  3.Jsonutlity支持私有变量（加特性），LitJson不支持
        //  4.JsonUtlity不支持字典，LitJson支持（但是键只能是字符串）
        //  5.Jsonutlity不能直接将 集合数据(一般就是通过Excel表导出的数据) 反序列化为数据集合（数组字典），LitJson可以
        //  6.Jsonutlity对自定义类不要求有无参构造，LitJson需要
        //  7.JsonUtlity存储空对象时会存储默认值而不是null，LitJson会存nu11

        //  基本都可以用,但LitJson会更广泛一点

        Test t = new Test();
        t.f = 1.4f;
        t.i = 5;
        t.dic = new Dictionary<string, int>() {
            { "1", 1 }};
        JsonMgr.Instance.SaveData(t, "Test");

        Test t2 = JsonMgr.Instance.LoadData<Test>("Test");
    }

    void Update()
    {
        
    }
}

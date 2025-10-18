using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Le2 : MonoBehaviour
{
    void Start()
    {
        //  用LitJson进行序列化:
        //  JsonMapper.ToJson(对象);

        //  注意事项:
        //  1.相对JsonUtility不需要加特性
        //  2.不能序列化私有变量
        //  3.支持字典类型,字典的键 建议都是字符串  因为Json的特点,Json中的键都会加上双引号
        //  4.需要引用LitJson命名空间
        //  5.LitJson可以准确的保存null类型


        //  反序列化:
        //  需要先把Json文件转成字符串,用File的方法
        //JsonMapper.ToObject<类名>(Json文件);

        //  注意:
        //  1.类机构需要 无参构造函数,否则反序列化时会报错
        //  2.字典虽然支持 但键的类型只能用字符串类型

        //  1.LitJson可以直接读取数据集合,但也是用数组存
        //  2.文本编码必须用UTF-8,否则无法加载
    }

    void Update()
    {
        
    }
}

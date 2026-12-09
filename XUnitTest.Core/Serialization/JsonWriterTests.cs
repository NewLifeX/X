using System.ComponentModel;
using NewLife;
using NewLife.Data;
using NewLife.Log;
using NewLife.Reflection;
using NewLife.Serialization;
using Xunit;

namespace XUnitTest.Serialization;

public class JsonWriterTests
{
    [Fact]
    public void Utc_Time()
    {
        var writer = new JsonWriter();

        var dt = DateTime.UtcNow;
        writer.Write(new { time = dt });

        var str = writer.GetString();
        Assert.NotEmpty(str);

        var js = new JsonParser(str);
        var dic = js.Decode() as IDictionary<String, Object>;
        Assert.NotNull(dic);

        var str2 = dic["time"];
        Assert.EndsWith("Z", str2 + "");
        Assert.Equal(dt.ToString("yyyy-MM-ddTHH:mm:ss") + "Z", str2);

        var dt2 = dic["time"].ToDateTime();
        Assert.Equal(DateTimeKind.Utc, dt2.Kind);
        Assert.Equal(dt.Trim(), dt2.Trim());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void UseUtc_Setting(Boolean useUTCDateTime)
    {
        var writer = new JsonWriter { UseUTCDateTime = useUTCDateTime };

        var dt = DateTime.Now;
        writer.Write(new { time = dt });

        var str = writer.GetString();
        Assert.NotEmpty(str);

        var js = new JsonParser(str);
        var dic = js.Decode() as IDictionary<String, Object>;
        Assert.NotNull(dic);

        if (useUTCDateTime)
        {
            var str2 = dic["time"];
            Assert.EndsWith("Z", str2 + "");
            Assert.Equal(dt.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss") + "Z", str2);

            var dt2 = dic["time"].ToDateTime();
            Assert.Equal(DateTimeKind.Utc, dt2.Kind);
            Assert.Equal(dt.ToUniversalTime().Trim(), dt2.Trim());
        }
        else
        {
            var str2 = dic["time"];
            Assert.False((str2 + "").EndsWith("Z"));
            Assert.Equal(dt.ToString("yyyy-MM-ddTHH:mm:ss"), str2);

            var dt2 = dic["time"].ToDateTime();
            Assert.NotEqual(DateTimeKind.Utc, dt2.Kind);
            Assert.Equal(dt.Trim(), dt2.Trim());
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FullTime_Setting(Boolean fullTime)
    {
        var writer = new JsonWriter();
        writer.Options.FullTime = fullTime;

        var dt = DateTime.Now;
        writer.Write(new { time = dt });

        var str = writer.GetString();
        Assert.NotEmpty(str);

        var js = new JsonParser(str);
        var dic = js.Decode() as IDictionary<String, Object>;
        Assert.NotNull(dic);

        if (fullTime)
        {
            Assert.Contains("T", str);

            var dto = DateTimeOffset.Now;
            var off = dto.Offset;
            var sign = off < TimeSpan.Zero ? "-" : "+";
            var abs = off.Duration();

            var str2 = dic["time"];
            // 偏移后缀随时区可为负（如 runner 上的 -07:00），正负号与时分均按机器实际时区计算
            Assert.Contains(sign, str);
            Assert.EndsWith(off.ToString(), str2 + ":00");
            Assert.Equal($"{dt:yyyy-MM-ddTHH:mm:ss.fffffff}{sign}{abs.Hours:00}:{abs.Minutes:00}", str2);

            var dt2 = dic["time"].ToDateTime();
            Assert.Equal(DateTimeKind.Local, dt2.Kind);
            Assert.Equal(dt.Trim(), dt2.Trim());
        }
        else
        {
            var str2 = dic["time"];
            Assert.False((str2 + "").EndsWith("Z"));
            Assert.Equal(dt.ToString("yyyy-MM-ddTHH:mm:ss"), str2);

            var dt2 = dic["time"].ToDateTime();
            Assert.Equal(DateTimeKind.Unspecified, dt2.Kind);
            Assert.Equal(dt.Trim(), dt2.Trim());
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void LowerCase_Setting(Boolean lowerCase)
    {
        var writer = new JsonWriter { LowerCase = lowerCase };

        writer.Write(new { UserName = "Stone" });

        var str = writer.GetString();
        var js = new JsonParser(str);
        var dic = js.Decode() as IDictionary<String, Object>;

        var key = dic.Keys.First();
        if (lowerCase)
            Assert.Equal("username", key);
        else
            Assert.Equal("UserName", key);
        Assert.Equal("Stone", dic["UserName"]);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CamelCase_Setting(Boolean camelCase)
    {
        var writer = new JsonWriter();
        writer.Options.PropertyNaming = camelCase ? PropertyNaming.CamelCase : PropertyNaming.None;

        writer.Write(new { UserName = "Stone" });

        var str = writer.GetString();
        var js = new JsonParser(str);
        var dic = js.Decode() as IDictionary<String, Object>;

        var key = dic.Keys.First();
        if (camelCase)
            Assert.Equal("userName", key);
        else
            Assert.Equal("UserName", key);
        Assert.Equal("Stone", dic["UserName"]);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void IgnoreNullValues_Setting(Boolean ignoreNullValues)
    {
        var writer = new JsonWriter();
        writer.Options.IgnoreNullValues = ignoreNullValues;

        writer.Write(new { Name = "", UserName = "Stone" });

        var str = writer.GetString();
        var js = new JsonParser(str);
        var dic = js.Decode() as IDictionary<String, Object>;

        var key = dic.Keys.First();
        if (ignoreNullValues)
            Assert.Equal("UserName", key);
        else
            Assert.Equal("Name", key);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void IgnoreReadOnlyProperties_Setting(Boolean ignoreReadOnlyProperties)
    {
        var writer = new JsonWriter { IgnoreReadOnlyProperties = ignoreReadOnlyProperties };

        writer.Write(new Model("Stone", "PPP"));

        var str = writer.GetString();
        var js = new JsonParser(str);
        var dic = js.Decode() as IDictionary<String, Object>;

        var key = dic.Keys.Last();
        if (ignoreReadOnlyProperties)
            Assert.Equal("Name", key);
        else
            Assert.Equal("Password", key);
    }

    class Model(String name, String pass)
    {
        public String Name { get; set; } = name;
        public String Password { get; } = pass;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void EnumTest(Boolean enumString)
    {
        // 字符串
        var writer = new JsonWriter();
        writer.Options.EnumString = enumString;

        var data = new { Level = LogLevel.Fatal };
        writer.Write(data);

        var js = new JsonParser(writer.GetString());
        var dic = js.Decode() as IDictionary<String, Object>;
        Assert.NotNull(dic);

        if (enumString)
            Assert.Equal("Fatal", dic["Level"]);
        else
        {
            Assert.Equal(5, dic["Level"]);
            Assert.Equal((Int32)LogLevel.Fatal, dic["Level"].ToInt());
        }
    }

    [Fact]
    public void ArrayTest()
    {
        var arr = new[] { 12, 34, 56, 78 };
        var str = JsonWriter.ToJson(arr, new JsonOptions());
        Assert.Equal("[12,34,56,78]", str);
    }

    [Fact]
    public void Array_匿名()
    {
        var arr = new[] { 12, 34, 56, 78 };
        var str = JsonWriter.ToJson(arr.Select(e => e + 100), new JsonOptions());
        Assert.Equal("[112,134,156,178]", str);
    }

    [Fact]
    public void Array_DbTable()
    {
        var dt = new DbTable
        {
            Columns = new[] { "id1", "id1", "id1", "id1" },
            Rows = new List<Object[]>(),
            Total = 1234,
        };
        dt.Rows.Add(new Object[] { 12, 34, 56, 78 });
        dt.Rows.Add(new Object[] { 87, 65, 43, 32 });

        var str = JsonWriter.ToJson(dt, new JsonOptions());
        Assert.Equal("{\"Columns\":[\"id1\",\"id1\",\"id1\",\"id1\"],\"Rows\":[[12,34,56,78],[87,65,43,32]],\"Total\":1234}", str);
    }

    [Fact]
    [DisplayName("数组 null 元素必须保留（JSON 标准）")]
    public void Array_NullElements_Preserved()
    {
        var arr = new Object?[] { 1, null, 3 };
        var str = JsonWriter.ToJson(arr, new JsonOptions { IgnoreNullValues = true });
        // JSON 标准：null 是合法 JSON 值，数组中的 null 必须保留
        Assert.Equal("[1,null,3]", str);
    }

    [Fact]
    [DisplayName("数组 null 元素保留（缩进模式）")]
    public void Array_NullElements_Indented()
    {
        var arr = new Object?[] { 1, null, 3 };
        var str = JsonWriter.ToJson(arr, new JsonOptions { IgnoreNullValues = true, WriteIndented = true });
        // 缩进模式下 null 也能正常输出
        Assert.Contains("null", str);
        Assert.Contains("1", str);
        Assert.Contains("3", str);
    }

    [Fact]
    [DisplayName("数组 null 元素保留（IgnoreNullValues=false 保持原行为）")]
    public void Array_NullElements_IgnoreOff()
    {
        var arr = new Object?[] { 1, null, 3 };
        var str = JsonWriter.ToJson(arr, new JsonOptions { IgnoreNullValues = false });
        Assert.Equal("[1,null,3]", str);
    }

    [Fact]
    [DisplayName("字典键含特殊字符时正确转义")]
    public void DictionaryKey_Escaping()
    {
        var dic = new Dictionary<String, Object?>
        {
            ["key\"with\"quotes"] = 1,
            ["back\\slash"] = 2,
            ["new\nline"] = 3,
        };
        var str = JsonWriter.ToJson(dic, new JsonOptions());
        // 必须可被 JsonParser 正确解析
        var js = new JsonParser(str);
        var parsed = js.Decode() as IDictionary<String, Object>;
        Assert.NotNull(parsed);
        Assert.Equal(3, parsed.Count);
        Assert.Equal(1, parsed["key\"with\"quotes"]);
        Assert.Equal(2, parsed["back\\slash"]);
        Assert.Equal(3, parsed["new\nline"]);
    }

    [Fact]
    [DisplayName("WriteString 输出 \\b 和 \\f 简写转义")]
    public void String_Escape_Bell_FormFeed()
    {
        var writer = new JsonWriter();
        writer.Write("a\bb\fc");
        var str = writer.GetString();
        // \b (0x08) 和 \f (0x0C) 应使用简写而非 \\u0008/\\u000C
        Assert.Equal("\"a\\bb\\fc\"", str);
    }

    [Fact]
    [DisplayName("DateTime 默认使用 ISO 8601 格式")]
    public void DateTime_ISO8601()
    {
        var dt = new DateTime(2026, 6, 22, 15, 30, 0, DateTimeKind.Utc);
        var writer = new JsonWriter();
        writer.Write(dt);
        var str = writer.GetString();
        // ISO 8601: T 分隔符，UTC 用 Z 后缀（非 " UTC"）
        Assert.Equal("\"2026-06-22T15:30:00Z\"", str);
    }

    [Fact]
    [DisplayName("DateTime 本地时间使用 ISO 8601 格式（无后缀）")]
    public void DateTime_ISO8601_Local()
    {
        var dt = new DateTime(2026, 6, 22, 15, 30, 0, DateTimeKind.Local);
        var writer = new JsonWriter();
        writer.Write(dt);
        var str = writer.GetString();
        // 应包含 T 分隔符
        Assert.Contains("T", str);
        // 不应包含 " UTC" 后缀
        Assert.DoesNotContain(" UTC", str);
    }

    [Fact]
    [DisplayName("IgnoreComment=false 时使用 #key 机制（合法 JSON）")]
    public void Comment_ValidJson()
    {
        var writer = new JsonWriter
        {
            IgnoreComment = false,
            Options = new JsonOptions { WriteIndented = true },
        };
        var obj = new { Name = "Stone" };
        writer.Write(obj);
        var str = writer.GetString();
        // 不应包含 // 注释（非法 JSON）
        Assert.DoesNotContain("//", str);
        // 应可被 JsonParser 正确解析
        var js = new JsonParser(str);
        var parsed = js.Decode() as IDictionary<String, Object>;
        Assert.NotNull(parsed);
        Assert.Equal("Stone", parsed["Name"]);
    }

    [Fact]
    public void UnicodeEncode()
    {
        var writer = new JsonWriter();

        writer.Write(new Model("Hello\u0001World", "智能Stone"));

        var str = writer.GetString();
        Assert.Equal("""{"Name":"Hello\u0001World","Password":"智能Stone"}""", str);

        var js = new JsonParser(str);
        var dic = js.Decode() as IDictionary<String, Object>;
        Assert.NotNull(dic);
        Assert.Equal("Hello\u0001World", dic["Name"]);
        Assert.Equal("智能Stone", dic["Password"]);
    }

    [Fact]
    [DisplayName("已登记成员访问器的类型走静态委托写出，成员集合与反射一致")]
    public void RegisteredAccessor_Preferred()
    {
        MemberAccessorTable.Clear(typeof(RegisteredModel));

        // 未登记时走反射，作为期望值
        var expectedWriter = new JsonWriter();
        expectedWriter.Write(new RegisteredModel { Id = 7, Name = "a\"b", Tags = ["x"] });
        var expected = expectedWriter.GetString();
        var expectedDic = new JsonParser(expected).Decode() as IDictionary<String, Object?>;
        Assert.NotNull(expectedDic);
        Assert.True(expectedDic.ContainsKey("Name"));
        Assert.True(expectedDic.ContainsKey("Tags"));

        // 仅登记部分成员，其余成员仍应输出
        MemberAccessorTable.Register(typeof(RegisteredModel), "Id", o => ((RegisteredModel)o).Id, null);

        try
        {
            var writer = new JsonWriter();
            writer.Write(new RegisteredModel { Id = 7, Name = "a\"b", Tags = ["x"] });
            var str = writer.GetString();
            var dic = new JsonParser(str).Decode() as IDictionary<String, Object?>;
            Assert.NotNull(dic);

            // 转义、集合与类型转换由写出器统一处理，静态委托只负责取值
            Assert.Equal(expectedDic.Keys.Count, dic.Keys.Count);
            foreach (var key in expectedDic.Keys)
                Assert.Equal(expectedDic[key] + "", dic[key] + "");
        }
        finally
        {
            MemberAccessorTable.Clear(typeof(RegisteredModel));
        }
    }

    [Fact]
    [DisplayName("取值委托抛 MissingMemberException 时回退反射，不丢成员")]
    public void RegisteredAccessor_SkippedOnFailure()
    {
        MemberAccessorTable.Clear(typeof(RegisteredModel));

        // 访问器指向实际不存在的成员，取值时抛 MissingMemberException，应回退反射而不是让整个序列化失败
        MemberAccessorTable.Register(typeof(RegisteredModel), "Gone", o => throw new MissingMemberException("Gone"), null);
        MemberAccessorTable.Register(typeof(RegisteredModel), "Id", o => ((RegisteredModel)o).Id, null);

        try
        {
            var writer = new JsonWriter();
            writer.Write(new RegisteredModel { Id = 1, Name = "n" });
            var str = writer.GetString();

            // Id 取自静态委托，Name/Tags 回退反射，未登记成员不能丢
            Assert.Equal("""{"Id":1,"Name":"n","Tags":[]}""", str);
        }
        finally
        {
            MemberAccessorTable.Clear(typeof(RegisteredModel));
        }
    }

    [Fact]
    [DisplayName("取值委托抛其他异常时照常向外抛出，不静默吞掉")]
    public void RegisteredAccessor_OtherExceptionPropagates()
    {
        MemberAccessorTable.Clear(typeof(RegisteredModel));
        MemberAccessorTable.Register(typeof(RegisteredModel), "Id", o => throw new InvalidOperationException("boom"), null);

        try
        {
            var writer = new JsonWriter();
            var ex = Assert.Throws<InvalidOperationException>(() => writer.Write(new RegisteredModel { Id = 1 }));
            Assert.Equal("boom", ex.Message);
        }
        finally
        {
            MemberAccessorTable.Clear(typeof(RegisteredModel));
        }
    }

    [Fact]
    [DisplayName("仅基类登记访问器时，按基类入口序列化派生实例仍能取到基类成员")]
    public void RegisteredAccessor_BaseDeclaredMember()
    {
        MemberAccessorTable.Clear(typeof(RegisteredDerived));

        // 生成器把基类成员登记到派生类型，这里只登记到基类，模拟按基类入口取值的场景
        MemberAccessorTable.Register(typeof(RegisteredBase), "Id", o => ((RegisteredBase)o).Id, null);

        try
        {
            var writer = new JsonWriter();
            writer.Write((RegisteredBase)new RegisteredDerived { Id = 2, Extra = "x" });
            var str = writer.GetString();

            Assert.Equal("""{"Id":2,"Extra":"x"}""", str);
        }
        finally
        {
            MemberAccessorTable.Clear(typeof(RegisteredBase));
        }
    }

    [Fact]
    [DisplayName("登记访问器的类型仍按反射元数据忽略不参与序列化的成员")]
    public void RegisteredAccessor_HonorIgnoreAttribute()
    {
        MemberAccessorTable.Clear(typeof(IgnoreModel));
        MemberAccessorTable.Register(typeof(IgnoreModel), "Id", o => ((IgnoreModel)o).Id, null);
        MemberAccessorTable.Register(typeof(IgnoreModel), "Secret", o => ((IgnoreModel)o).Secret, null);

        try
        {
            var writer = new JsonWriter();
            writer.Write(new IgnoreModel { Id = 1, Secret = "s", Name = "n" });
            var str = writer.GetString();

            Assert.Equal("""{"Id":1,"Name":"n"}""", str);
        }
        finally
        {
            MemberAccessorTable.Clear(typeof(IgnoreModel));
        }
    }

    class RegisteredModel
    {
        public Int32 Id { get; set; }
        public String Name { get; set; }
        public String[] Tags { get; set; } = [];
    }

    class RegisteredBase
    {
        public Int32 Id { get; set; }
    }

    class RegisteredDerived : RegisteredBase
    {
        public String Extra { get; set; }
    }

    class IgnoreModel
    {
        public Int32 Id { get; set; }

        [System.Runtime.Serialization.IgnoreDataMember]
        public String Secret { get; set; }

        public String Name { get; set; }
    }
}
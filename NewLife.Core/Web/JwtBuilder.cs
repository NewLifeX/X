using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using NewLife.Data;
using NewLife.Security;
using NewLife.Serialization;

namespace NewLife.Web;

/// <summary>Jwt编码委托</summary>
/// <param name="data"></param>
/// <param name="secrect"></param>
/// <returns></returns>
public delegate Byte[] JwtEncodeDelegate(Byte[] data, String secrect);

/// <summary>Jwt解码委托</summary>
/// <param name="data"></param>
/// <param name="secrect"></param>
/// <param name="signature"></param>
/// <returns></returns>
public delegate Boolean JwtDecodeDelegate(Byte[] data, String secrect, Byte[] signature);

/// <summary>JSON Web Token</summary>
/// <remarks>
/// 主要问题：
/// 1，JWT默认不加密，但可以加密。生成原始令牌后，可以使用该令牌再次对其进行加密。
/// 2，当JWT未加密时，私密数据无法通过JWT传输。
/// 3，JWT不仅可用于认证，还可用于信息交换。善用JWT有助于减少服务器请求数据库的次数。
/// 4，JWT的最大缺点是服务器不保存会话状态，所以在使用期间不可能取消令牌或更改令牌的权限。也就是说，一旦JWT签发，在有效期内将会一直有效。
/// 5，JWT本身包含认证信息，因此一旦信息泄露，任何人都可以获得令牌的所有权限。为了减少盗用，JWT的有效期不宜设置太长。对于某些重要操作，用户在使用时应该每次都进行进行身份验证。
/// 6，为了减少盗用和窃取，JWT不建议使用HTTP协议来传输代码，而是使用加密的HTTPS协议进行传输。
/// </remarks>
public class JwtBuilder : IExtend
{
    #region 属性
    /// <summary>颁发者</summary>
    public String? Issuer { get; set; }

    /// <summary>主体所有人。可以存放userid/roleid等，作为用户唯一标识</summary>
    public String? Subject { get; set; }

    /// <summary>受众</summary>
    public String? Audience { get; set; }

    /// <summary>有效期。默认2小时</summary>
    public DateTime Expire { get; set; } = Runtime.UtcNow.ToLocalTime().DateTime.AddHours(2);

    /// <summary>生效时间，在此之前是无效的</summary>
    public DateTime NotBefore { get; set; }

    /// <summary>颁发时间</summary>
    public DateTime IssuedAt { get; set; }

    /// <summary>标识</summary>
    public String? Id { get; set; }

    /// <summary>算法。默认HS256。显式设置后作为验证时的期望算法，令牌声明的算法不一致将验证失败（防算法混淆）</summary>
    public String Algorithm
    {
        get => _algorithm;
        set { _algorithm = value; _algorithmByUser = true; }
    }

    private String _algorithm = "HS256";
    private Boolean _algorithmByUser;

    /// <summary>令牌声明的算法。由 <see cref="Parse"/> 从令牌头部解析得到，只读，便于调用方核对</summary>
    public String? TokenAlgorithm { get; private set; }

    /// <summary>令牌类型。默认JWT</summary>
    public String? Type { get; set; }

    /// <summary>密钥</summary>
    public String? Secret { get; set; }

    /// <summary>数据项</summary>
    public IDictionary<String, Object?> Items { get; private set; } = new Dictionary<String, Object?>(StringComparer.OrdinalIgnoreCase);

    /// <summary>设置 或 获取 数据项</summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public Object? this[String key] { get => Items.TryGetValue(key, out var obj) ? obj : null; set => Items[key] = value; }
    #endregion

    #region 构造
    static JwtBuilder()
    {
        RegisterAlgorithm("HS256", (d, s) => d.SHA256(s.GetBytes()), null);
        RegisterAlgorithm("HS384", (d, s) => d.SHA384(s.GetBytes()), null);
        RegisterAlgorithm("HS512", (d, s) => d.SHA512(s.GetBytes()), null);

        RegisterAlgorithm("RS256", RSAHelper.SignSha256, RSAHelper.VerifySha256);
        RegisterAlgorithm("RS384", RSAHelper.SignSha384, RSAHelper.VerifySha384);
        RegisterAlgorithm("RS512", RSAHelper.SignSha512, RSAHelper.VerifySha512);
    }
    #endregion

    #region JWT方法
    /// <summary>编码目标对象，生成令牌</summary>
    /// <param name="payload"></param>
    /// <returns></returns>
    public String Encode(Object payload)
    {
        if (Secret.IsNullOrEmpty()) throw new ArgumentNullException(nameof(Secret));

        var now = Runtime.UtcNow.ToLocalTime().DateTime;

        var dic = payload.ToDictionary();
        if (!dic.ContainsKey("iss") && !Issuer.IsNullOrEmpty()) dic["iss"] = Issuer;
        if (!dic.ContainsKey("sub") && !Subject.IsNullOrEmpty()) dic["sub"] = Subject;
        if (!dic.ContainsKey("aud") && !Audience.IsNullOrEmpty()) dic["aud"] = Audience;
        if (!dic.ContainsKey("exp") && Expire.Year > 2000) dic["exp"] = Expire.ToUniversalTime().ToInt();
        if (!dic.ContainsKey("nbf") && NotBefore.Year > 2000) dic["nbf"] = NotBefore.ToUniversalTime().ToInt();
        if (!dic.ContainsKey("iat")) dic["iat"] = (IssuedAt.Year > 2000 ? IssuedAt : now).ToUniversalTime().ToInt();
        if (!dic.ContainsKey("jti") && !Id.IsNullOrEmpty()) dic["jti"] = Id;

        // 头部
        var alg = Algorithm ?? "HS256";
        var hs = new Dictionary<String, Object>
        {
            ["alg"] = alg
        };
        if (!hs.ContainsKey("typ") && !Type.IsNullOrEmpty()) hs["typ"] = Type;
        var header = hs.ToJson().GetBytes().ToUrlBase64();

        // 主题
        var body = dic.ToJson().GetBytes().ToUrlBase64();

        // 签名
        var data = $"{header}.{body}".GetBytes();
        //var sign = alg switch
        //{
        //    "HS256" => data.SHA256(Secret.GetBytes()),
        //    "HS384" => data.SHA384(Secret.GetBytes()),
        //    "HS512" => data.SHA512(Secret.GetBytes()),
        //    "RS256" => RSAHelper.SignSha256(data, Secret),
        //    "RS384" => RSAHelper.SignSha384(data, Secret),
        //    "RS512" => RSAHelper.SignSha512(data, Secret),
        //    "ES256" => ECDsaHelper.SignSha256(data, Secret),
        //    "ES384" => ECDsaHelper.SignSha384(data, Secret),
        //    "ES512" => ECDsaHelper.SignSha512(data, Secret),
        //    _ => throw new InvalidOperationException($"不支持的算法[{alg}]"),
        //};

        if (_encodes.TryGetValue(alg, out var enc) && enc != null)
        {
            var sign = enc(data, Secret);

            return $"{header}.{body}.{sign.ToUrlBase64()}";
        }

        throw new InvalidOperationException(L.T("Unsupported algorithm [{0}]", alg));
    }

    /// <summary>分析令牌</summary>
    /// <remarks>解析头部与载荷；令牌声明的算法写入 <see cref="TokenAlgorithm"/>，未显式指定 <see cref="Algorithm"/> 时同步采用该算法</remarks>
    /// <param name="token"></param>
    /// <returns></returns>
    public String[]? Parse(String token)
    {
        var ts = token.Split('.');
        if (ts.Length != 3) return null;

        TokenAlgorithm = null;

        // 头部与载荷。Base64/UTF8/JSON 畸形一律按"格式不正确"处理：令牌来自调用方或攻击者，不能让异常穿透。
        // 不同 JSON 宿主与运行时抛出的异常类型并不一致（FastJson 抛 XException，System.Text.Json 抛 JsonException），故全量捕获
        IDictionary<String, Object?>? header;
        IDictionary<String, Object?>? body;
        try
        {
            header = ts[0].ToBase64().ToStr().DecodeJson();
            body = ts[1].ToBase64().ToStr().DecodeJson();
        }
        catch (Exception)
        {
            return null;
        }

        // 头部
        if (header == null) return null;

        if (header.TryGetValue("alg", out var alg) && alg != null)
        {
            TokenAlgorithm = alg + "";
            // 未显式指定算法时采用令牌声明的算法（自动识别，向后兼容）；
            // 显式指定则保持不变，TryDecode 校验两者一致，防止令牌降级算法绕过验证
            if (!_algorithmByUser) _algorithm = alg + "";
        }
        if (header.TryGetValue("typ", out var typ)) Type = typ + "";

        // 主体
        if (body != null)
        {
            Items = body;

            if (body.TryGetValue("iss", out var value)) Issuer = value + "";
            if (body.TryGetValue("sub", out value)) Subject = value + "";
            if (body.TryGetValue("aud", out value)) Audience = value + "";
            if (body.TryGetValue("exp", out value)) Expire = value.ToDateTime().ToLocalTime();
            if (body.TryGetValue("nbf", out value)) NotBefore = value.ToDateTime().ToLocalTime();
            if (body.TryGetValue("iat", out value)) IssuedAt = value.ToDateTime().ToLocalTime();
            if (body.TryGetValue("jti", out value)) Id = value + "";
        }

        return ts;
    }

    /// <summary>解码令牌，得到目标对象</summary>
    /// <remarks>输入畸形（Base64、未知算法等）不抛异常，一律返回 false 并给出失败消息</remarks>
    /// <param name="token"></param>
    /// <param name="message"></param>
    /// <returns></returns>
    public Boolean TryDecode(String token, [NotNullWhen(false)] out String? message)
    {
        message = L.T("Invalid JWT format.");

        //if (Secret.IsNullOrEmpty()) throw new ArgumentNullException(nameof(Secret));

        var ts = Parse(token);
        if (ts == null) return false;

        // 验证关键字段
        var now = Runtime.UtcNow.ToLocalTime().DateTime;
        if (Expire.Year > 2000 && Expire < now)
        {
            message = L.T("Token has expired.");
            return false;
        }
        if (NotBefore.Year > 2000 && now < NotBefore)
        {
            message = L.T("Token is not yet valid.");
            return false;
        }
        if (Secret.IsNullOrEmpty())
        {
            message = L.T("Secret is not configured.");
            return false;
        }

        // 算法钉死：显式指定算法后，令牌声明的算法必须一致，防止攻击者用降级算法绕过验证
        var tokenAlg = TokenAlgorithm ?? Algorithm;
        if (_algorithmByUser && !tokenAlg.EqualIgnoreCase(Algorithm))
        {
            message = L.T("Algorithm mismatch: the token uses [{0}] but [{1}] is expected.", tokenAlg, Algorithm);
            return false;
        }

        // 防算法混淆：对称算法以非对称密钥材料（PEM/XML/JWK/紧凑Base64形式的公钥）作 HMAC 密钥时，公开的公钥即可伪造签名（RS256→HS256 降级攻击）
        if (tokenAlg.StartsWithIgnoreCase("HS") && IsAsymmetricKey(Secret))
        {
            message = L.T("Algorithm confusion: a symmetric algorithm must not use an asymmetric key as the secret.");
            return false;
        }

        message = null;

        // 验证签名
        var data = $"{ts[0]}.{ts[1]}".GetBytes();
        //switch (Algorithm)
        //{
        //    case "RS256": return RSAHelper.VerifySha256(data, Secret, ts[2].ToBase64());
        //    case "RS384": return RSAHelper.VerifySha384(data, Secret, ts[2].ToBase64());
        //    case "RS512": return RSAHelper.VerifySha512(data, Secret, ts[2].ToBase64());
        //    case "ES256": return ECDsaHelper.VerifySha256(data, Secret, ts[2].ToBase64());
        //    case "ES384": return ECDsaHelper.VerifySha384(data, Secret, ts[2].ToBase64());
        //    case "ES512": return ECDsaHelper.VerifySha512(data, Secret, ts[2].ToBase64());
        //}

        //var sec = Secret.GetBytes();
        //var sign = Algorithm switch
        //{
        //    "HS256" => data.SHA256(sec),
        //    "HS384" => data.SHA384(sec),
        //    "HS512" => data.SHA512(sec),
        //    _ => throw new InvalidOperationException($"不支持的算法[{alg}]"),
        //};
        //return sign.ToUrlBase64() == ts[2];

        if (_decodes.TryGetValue(Algorithm, out var dec))
        {
            if (dec != null)
            {
                // 签名段可能畸形（攻击者可控），解码失败按格式不正确处理
                Byte[] sig;
                try
                {
                    sig = ts[2].ToBase64();
                }
                catch (FormatException)
                {
                    message = L.T("Invalid JWT format.");
                    return false;
                }

                // 失败时给出具体消息，成功时保持 null（调用方约定）
                Boolean ok;
                try
                {
                    ok = dec(data, Secret, sig);
                }
                catch (Exception)
                {
                    // 令牌声明的算法与当前密钥可能不配套（如 RS256 配普通 HMAC 串），底层密码学库会抛异常；
                    // 算法由攻击者可控，Try 语义下按验证失败处理，不能让异常穿透
                    message = L.T("Signature verification failed.");
                    return false;
                }
                if (!ok) message = L.T("Signature verification failed.");

                return ok;
            }

            // 没有验证算法，对比签名
            if (_encodes.TryGetValue(Algorithm, out var enc) && enc != null)
            {
                var ok = enc(data, Secret).ToUrlBase64() == ts[2];
                if (!ok) message = L.T("Signature verification failed.");

                return ok;
            }
        }

        // 未知算法按验证失败处理：令牌头部由攻击者可控，不能抛异常（Try 语义 + 避免未处理异常放大为 500）
        message = L.T("Unsupported algorithm [{0}].", Algorithm);
        return false;
    }
    #endregion

    #region 辅助
    /// <summary>判断密钥是否为非对称密钥材料（PEM / .NET XML / JWK，或紧凑 Base64 的 RSA/ECDsa 密钥）。仅用于识别"公钥被当对称密钥"的算法混淆场景</summary>
    /// <remarks>先做 PEM/XML/JWK 字符串快速识别；紧凑 Base64 形态无法从字符串区分，再尝试真实解析 RSA/ECDsa 密钥，解析失败按"非非对称密钥"处理，探测异常不向外抛。
    /// 任何非对称密钥序列化都远超32字符，用长度过滤普通短密钥，避免高频 HMAC 验证路径付出无谓的解析成本</remarks>
    /// <param name="secret">密钥</param>
    /// <returns></returns>
    private static Boolean IsAsymmetricKey(String secret)
    {
        // 快速识别：PEM/XML/JWK 形态一眼可辨
        if (secret.Contains("-----BEGIN") || secret.Contains("<RSAKeyValue") || secret.Contains("\"kty\"")) return true;

        // 长度过滤：普通短密钥无需进入解析路径
        if (secret.Length < 32) return false;

        // 真格式探测：紧凑 Base64 密钥（如 RSAHelper.WriteParameters 产出）只能靠真实解析识别
        try
        {
            using var rsa = RSAHelper.Create(secret);
            return true;
        }
        catch (Exception)
        {
            // 普通 HMAC 密钥解析失败，继续探测 ECDsa
        }

        try
        {
            using var ecdsa = ECDsaHelper.Create(secret);
            if (ecdsa != null) return true;
        }
        catch (Exception)
        {
            // 普通 HMAC 密钥解析失败，按非非对称密钥处理
        }

        return false;
    }
    #endregion

    #region 算法管理
    // 并发字典：RegisterAlgorithm 可能在运行期注册（如测试/插件），普通字典并发读写会破坏内部结构
    private static readonly ConcurrentDictionary<String, JwtEncodeDelegate> _encodes = new(StringComparer.OrdinalIgnoreCase);
    private static readonly ConcurrentDictionary<String, JwtDecodeDelegate?> _decodes = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>注册算法的编解码实现</summary>
    /// <param name="algorithm"></param>
    /// <param name="encode"></param>
    /// <param name="decode"></param>
    public static void RegisterAlgorithm(String algorithm, JwtEncodeDelegate encode, JwtDecodeDelegate? decode)
    {
        _encodes[algorithm] = encode;
        _decodes[algorithm] = decode;
    }
    #endregion
}
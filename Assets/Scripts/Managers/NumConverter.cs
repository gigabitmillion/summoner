using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text; // StringBuilder用の名前空間
using System.Linq; // 追加: System.Linq 名前空間

public class NumConverter : MonoBehaviour
{
    public static NumConverter Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // すでに存在するインスタンスがある場合、新たなインスタンスを破棄する
    }

    public class JpnNumUnits
    {

        public long Mur { get; set; } // 無量大数 10e68
        public int Fuk { get; set; } // 不可思議 10e64
        public int Nay { get; set; } // 那由他 10e60
        public int Aso { get; set; } // 阿僧祇 10e56
        public int Gou { get; set; } // 恒河沙 10e52
        public int Gok { get; set; } // 極 10e48
        public int Sai { get; set; } // 載 10e44
        public int Sei { get; set; } // 正 10e40
        public int Kan { get; set; } // 澗 10e36
        public int Kou { get; set; } // 溝 10e32
        public int Jou { get; set; } // 穣 10e28
        public int Jo  { get; set; } // 矛(秭) 10e24
        public int Gai { get; set; } // 亥(垓) 10e20
        public int Kei { get; set; } // 京 10e16
        public int Cho { get; set; } // 兆 10e12
        public int Oku { get; set; } // 億 10e8
        public int Man { get; set; } // 万 10e4
        public int Sen { get; set; } // 千以下
    }

    public JpnNumUnits CalculateJpnNumUnits(double value)
    {
        JpnNumUnits units = new JpnNumUnits
        {
            Mur = (long)(value / 1e68), // 無量大数
            Fuk = (int)(value % 1e68 / 1e64), // 不可思議
            Nay = (int)(value % 1e64 / 1e60), // 那由他
            Aso = (int)(value % 1e60 / 1e56), // 阿僧祇
            Gou = (int)(value % 1e56 / 1e52), // 恒河沙
            Gok = (int)(value % 1e52 / 1e48), // 極
            Sai = (int)(value % 1e48 / 1e44), // 載
            Sei = (int)(value % 1e44 / 1e40), // 正
            Kan = (int)(value % 1e40 / 1e36), // 澗
            Kou = (int)(value % 1e36 / 1e32), // 溝
            Jou = (int)(value % 1e32 / 1e28), // 穣
            Jo  = (int)(value % 1e28 / 1e24), // 矛
            Gai = (int)(value % 1e24 / 1e20), // 亥
            Kei = (int)(value % 1e20 / 1e16), // 京
            Cho = (int)(value % 1e16 / 1e12), // 兆
            Oku = (int)(value % 1e12 / 1e8), // 億
            Man = (int)(value % 1e8 / 1e4), // 万
            Sen = (int)(value % 1e4) // 千以下
        };

        return units;
    }


    public string ConvertFormatJpnNumTextFull(double value)
    {
        JpnNumUnits units = CalculateJpnNumUnits(value);
        string formattedText = "";

        if (units.Mur > 0)                                      formattedText += units.Mur + "無量大数";
        if (units.Fuk > 0 || (units.Mur > 0 && units.Fuk == 0)) formattedText += units.Fuk + "不可思議";
        if (units.Nay > 0 || (units.Fuk > 0 && units.Nay == 0)) formattedText += units.Nay + "那由他";
        if (units.Aso > 0 || (units.Nay > 0 && units.Aso == 0)) formattedText += units.Aso + "阿僧祇";
        if (units.Gou > 0 || (units.Aso > 0 && units.Gou == 0)) formattedText += units.Gou + "恒河沙";
        if (units.Gok > 0 || (units.Gou > 0 && units.Gok == 0)) formattedText += units.Gok + "極";
        if (units.Sai > 0 || (units.Gok > 0 && units.Sai == 0)) formattedText += units.Sai + "載";
        if (units.Sei > 0 || (units.Sai > 0 && units.Sei == 0)) formattedText += units.Sei + "正";
        if (units.Kan > 0 || (units.Sei > 0 && units.Kan == 0)) formattedText += units.Kan + "澗";
        if (units.Kou > 0 || (units.Kan > 0 && units.Kou == 0)) formattedText += units.Kou + "溝";
        if (units.Jou > 0 || (units.Kou > 0 && units.Jou == 0)) formattedText += units.Jou + "穣";
        if (units.Jo > 0 || (units.Jou > 0 && units.Jo == 0))   formattedText += units.Jo + "矛";
        if (units.Gai > 0 || (units.Jo > 0 && units.Gai == 0))  formattedText += units.Gai + "亥";
        if (units.Kei > 0 || (units.Gai > 0 && units.Kei == 0)) formattedText += units.Kei + "京";
        if (units.Cho > 0 || (units.Kei > 0 && units.Cho == 0)) formattedText += units.Cho + "兆";
        if (units.Oku > 0 || (units.Cho > 0 && units.Oku == 0)) formattedText += units.Oku + "億";
        if (units.Man > 0 || (units.Oku > 0 && units.Man == 0)) formattedText += units.Man + "万";
        if (units.Sen > 0)
        {
            if (!((units.Mur > 0 || units.Fuk > 0 || units.Nay > 0 || units.Aso > 0 || units.Gou > 0 || units.Gok > 0 || units.Sai > 0 || units.Sei > 0 || units.Kan > 0 || units.Kou > 0 || units.Jou > 0 || units.Jou > 0 || units.Jo > 0 || units.Gai > 0 || units.Kei > 0 || units.Cho > 0 || units.Oku > 0 || units.Man > 0) && units.Sen == 0))
            {
                formattedText += units.Sen.ToString();
            }
        }
        return formattedText == "" ? "0" : formattedText;
    }

    public string ConvertFormatJpnNumTextTwoDigit(double value)
    {
        JpnNumUnits units = CalculateJpnNumUnits(value);
        string formattedText = "";

        if (units.Mur > 0)
        {
            formattedText += units.Mur + "無量大数";
            return formattedText;
        }

        if (units.Fuk > 0)
        {
            formattedText += units.Fuk + "不可思議";
            return formattedText;
        }

        if (units.Nay > 0)
        {
            formattedText += units.Nay + "那由他";
            return formattedText;
        }

        if (units.Aso > 0)
        {
            formattedText += units.Aso + "阿僧祇";
            return formattedText;
        }

        if (units.Gou > 0)
        {
            formattedText += units.Gou + "恒河沙";
            return formattedText;
        }

        if (units.Gok > 0)
        {
            formattedText += units.Gok + "極";
            if (units.Sai > 0 || (units.Gok > 0 && units.Sai == 0)) formattedText += units.Sai + "載";
            return formattedText;
        }

        if (units.Sai > 0)
        {
            formattedText += units.Sai + "載";
            if (units.Sei > 0 || (units.Sei > 0 && units.Sai == 0)) formattedText += units.Sei + "正";
            return formattedText;
        }

        if (units.Sei > 0)
        {
            formattedText += units.Sei + "正";
            if (units.Kan > 0 || (units.Sei > 0 && units.Kan == 0)) formattedText += units.Kan + "澗";
            return formattedText;
        }

        if (units.Kan > 0)
        {
            formattedText += units.Kan + "澗";
            if (units.Kou > 0 || (units.Kan > 0 && units.Kou == 0)) formattedText += units.Kou + "溝";
            return formattedText;
        }

        if (units.Kou > 0)
        {
            formattedText += units.Kou + "溝";
            if (units.Jou > 0 || (units.Kou > 0 && units.Jou == 0)) formattedText += units.Jou + "穣";
            return formattedText;
        }

        if (units.Jou > 0)
        {
            formattedText += units.Jou + "穣";
            if (units.Jo > 0 || (units.Jou > 0 && units.Jo == 0)) formattedText += units.Jo + "矛";
            return formattedText;
        }

        if (units.Jo > 0)
        {
            formattedText += units.Jo + "矛";
            if (units.Gai > 0 || (units.Jo > 0 && units.Gai == 0)) formattedText += units.Gai + "亥";
            return formattedText;
        }

        if (units.Gai > 0)
        {
            formattedText += units.Gai + "亥";
            if (units.Kei > 0 || (units.Gai > 0 && units.Kei == 0)) formattedText += units.Kei + "京";
            return formattedText;
        }

        if (units.Kei > 0)
        {
            formattedText += units.Kei + "京";
            if (units.Cho > 0 || (units.Kei > 0 && units.Cho == 0)) formattedText += units.Cho + "兆";
            return formattedText;
        }

        if (units.Cho > 0)
        {
            formattedText += units.Cho + "兆";
            if (units.Oku > 0 || (units.Cho > 0 && units.Oku == 0)) formattedText += units.Oku + "億";
            return formattedText;
        }

        if (units.Oku > 0)
        {
            formattedText += units.Oku + "億";
            if (units.Man > 0 || (units.Oku > 0 && units.Man == 0)) formattedText += units.Man + "万";
            return formattedText;
        }

        return ConvertFormatJpnNumTextFull(value);
    }

    /*
    public string ConvertFormatJpnNumTextTopDigit(long value)
    {
        JpnNumUnits units = CalculateJpnNumUnits(value);

        if (units.Jou >= 1) return units.Jou + "穣";
        if (units.Jo  >= 1) return units.Jo + "矛";
        if (units.Gai >= 1) return units.Gai + "亥";
        if (units.Kei >= 1) return units.Kei + "京";
        if (units.Cho >= 1) return units.Cho + "兆";
        if (units.Oku >= 1) return units.Oku + "億";
        if (units.Man >= 1) return units.Man + "万";
        return value.ToString(); // 万未満の場合は数値そのものを文字列として返す
    }
    */

    public string ConvertFormatJpnNumTextTopDigitPlus(double value)
    {
        JpnNumUnits units = CalculateJpnNumUnits(value);
        string formattedText = "";

        if (units.Mur > 0)
        {
            formattedText += units.Mur + "無量大数";
            return formattedText;
        }

        if (units.Fuk > 0)
        {
            formattedText += units.Fuk + "不可思議";
            return formattedText;
        }

        if (units.Nay > 0)
        {
            formattedText += units.Nay + "那由他";
            return formattedText;
        }

        if (units.Aso > 0)
        {
            formattedText += units.Aso + "阿僧祇";
            return formattedText;
        }

        if (units.Gou > 0)
        {
            formattedText += units.Gou + "恒河沙";
            return formattedText;
        }

        if (units.Gok > 0)
        {
            formattedText += units.Gok + "極";
            if (units.Gok < 10 && units.Sai > 0) formattedText += units.Sai + "載";
            return formattedText;
        }

        if (units.Sai > 0)
        {
            formattedText += units.Sai + "載";
            if (units.Sai < 10 && units.Sei > 0) formattedText += units.Sei + "正";
            return formattedText;
        }

        if (units.Sei > 0)
        {
            formattedText += units.Sei + "正";
            if (units.Sei < 10 && units.Kan > 0) formattedText += units.Kan + "澗";
            return formattedText;
        }

        if (units.Kan > 0)
        {
            formattedText += units.Kan + "澗";
            if (units.Kan < 10 && units.Kou > 0) formattedText += units.Kou + "溝";
            return formattedText;
        }

        if (units.Kou > 0)
        {
            formattedText += units.Kou + "溝";
            if (units.Kou < 10 && units.Jou > 0) formattedText += units.Jou + "穣";
            return formattedText;
        }

        if (units.Jou > 0)
        {
            formattedText += units.Jou + "穣";
            if (units.Jou < 10 && units.Jo > 0) formattedText += units.Jo + "矛";
            return formattedText;
        }

        if (units.Jo > 0)
        {
            formattedText += units.Jo + "矛";
            if (units.Jo < 10 && units.Gai > 0) formattedText += units.Gai + "亥";
            return formattedText;
        }

        if (units.Gai > 0)
        {
            formattedText += units.Gai + "亥";
            if (units.Gai < 10 && units.Kei > 0) formattedText += units.Kei + "京";
            return formattedText;
        }

        if (units.Kei > 0)
        {
            formattedText += units.Kei + "京";
            if (units.Kei < 10 && units.Cho > 0) formattedText += units.Cho + "兆";
            return formattedText;
        }

        if (units.Cho > 0)
        {
            formattedText += units.Cho + "兆";
            if (units.Cho < 10 && units.Oku > 0) formattedText += units.Oku + "億";
            return formattedText;
        }

        if (units.Oku > 0)
        {
            formattedText += units.Oku + "億";
            if (units.Oku < 10 && units.Man > 0) formattedText += units.Man + "万";
            return formattedText;
        }

        if (units.Man > 0)
        {
            formattedText += units.Man + "万";
            if (units.Man < 10 && units.Sen > 0) formattedText += units.Sen + "";
            return formattedText;
        }

        return formattedText += units.Sen + ""; // 万未満の場合は数値そのものを文字列として返す
    }

    /*
    public string ConvertFormatJpnNumTextTwoDigit(double Value)
    {
        string formattedText = "";
        double kei = Value / 10000000000000000; // 京単位
        double cho = (Value % 10000000000000000) / 1000000000000; // 兆単位
        double oku = (Value % 1000000000000) / 100000000; // 億単位
        double man = (Value % 100000000) / 10000; // 万単位

        if (kei > 0)
        {
            if (kei > 0) formattedText += kei + "京";
            if (cho > 0 || kei > 0) formattedText += cho + "兆";
            return formattedText;
        }
        else if (cho > 0)
        {
            if (cho > 0) formattedText += cho + "兆";
            if (oku > 0 || cho > 0) formattedText += oku + "億";
            return formattedText;
        }
        else if (oku > 0)
        {
            if (oku > 0) formattedText += oku + "億";
            if (man > 0 || oku > 0) formattedText += man + "万";
            return formattedText;
        }
        else
        {
            return ConvertFormatJpnNumTextFull(Value);
        }
    }

    public string ConvertFormatJpnNumTextTopDigit(long Value)
    {
        if (Value >= 10000000000000000) return (Value / 10000000000000000) + "京";
        if (Value >= 1000000000000) return (Value / 1000000000000) + "兆";
        if (Value >= 100000000) return (Value / 100000000) + "億";
        if (Value >= 10000) return (Value / 10000) + "万";
        return Value.ToString(); // 万未満の場合は数値そのものを文字列として返す
    }

    public string ConvertFormatJpnNumTextTopDigitPlus(double Value)
    {
        double kei =  Value / 10000000000000000;
        double cho = (Value % 10000000000000000) / 1000000000000;
        double oku = (Value % 1000000000000) / 100000000;
        double man = (Value % 100000000) / 10000;
        double sen =  Value % 10000; // 千以下

        if (kei > 0)
        {
            if (kei < 10 && cho > 0) return kei + "京" + cho + "兆";
            return kei + "京";
        }
        if (cho > 0)
        {
            if (cho < 10 && oku > 0) return cho + "兆" + oku + "億";
            return cho + "兆";
        }
        if (oku > 0)
        {
            if (oku < 10 && man > 0) return oku + "億" + man + "万";
            return oku + "億";
        }
        if (man > 0)
        {
            if (man < 10 && sen > 0) return man + "万" + sen;
            return man + "万";
        }
        return Value.ToString();
    }
    */
}

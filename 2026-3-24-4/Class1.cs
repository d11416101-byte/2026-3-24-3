using System;

public class Test
{
    // 私有成員變數 (Fields)
    private int Mid;
    private int Final;

    // 建構子 (Constructor)：初始化期中與期末分數
    public Test(int Mid, int Final)
    {
        this.Mid = Mid;
        this.Final = Final;
    }

    // Setter：設定期中考分數
    public void SetMid(int Mid)
    {
        this.Mid = Mid;
    }

    // Setter：設定期末考分數
    public void SetFinal(int Final)
    {
        this.Final = Final;
    }

    // Getter：取得期中考分數 (原圖拼寫為 GettMid)
    public int GettMid()
    {
        return Mid;
    }

    // Getter：取得期末考分數
    public int GetFinal()
    {
        return Final;
    }
}
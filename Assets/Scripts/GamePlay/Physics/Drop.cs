using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// کلاس فیزیکی 
/// برای انیمیشن افتادن اشیاع از دید بالا استفاده میشه.
/// مثلا افتادن پوکه خالی گلوله از اسلحهع اون انیمیشن برخورد با زمین , از این فیزیک استفاده میشه
/// 
/// </summary>
public class Drop : MonoBehaviour 
{
    /// <summary>
    /// زمانی که شیع به زمین میخوره
    /// </summary>
    public System.Action OnHitground;

    /// <summary>
    /// نیروی ابتدایی زمانی که شروع میشه
    /// </summary>
    public Vector2 InitialForce;
    /// <summary>
    /// نیروی مقابل زمان برخورد با زمین 
    /// </summary>
    public Vector2 BounceForce;

    /// <summary>
    /// نیروی گشتاور ابتدایی
    /// </summary>
    public float InitialTorque;
    /// <summary>
    /// میزان سفتی و منعکس کردن نیرو زمانی که به زمین برخورد میکنه
    /// </summary>
    public float FrictionScale;
    /// <summary>
    /// ارتفاع افتادن
    /// </summary>
    public float FallHeight;

    /// <summary>
    /// تعداد دفعات برخورد با زمین
    /// </summary>
    public int Maxhitcount = 1;

    /// <summary>
    /// عدد ثابتی که نمایانگر
    /// تعداد فریم هایی که طول میکشه یک شیع به زمین برخورد کنه به فاصله یک متری از سطح زمین
    /// </summary>
    const int STANDARDFRAMINGTIME = 75;
    int timerframe;
    int framecounter;
    float frictionforce;
    int hitcount;

    protected Rigidbody2D rigid;

    protected virtual void Start()
    {
        rigid = GetComponent<Rigidbody2D>();

        Action();
    }

    protected virtual void FixedUpdate()
    {

        if (timerframe == 0 || hitcount > Maxhitcount)
        {
            StopMoveing();

            return;
        }

        framecounter++;

        if (framecounter % timerframe != 0)
            return;

        framecounter = 0;

        frictionforce = BounceForce.y * FrictionScale;
        rigid.velocity = Vector2.zero;
        rigid.AddForce(new Vector2(BounceForce.x, frictionforce));

        timerframe = (int)(timerframe * FrictionScale);


        hitcount++;

        if(OnHitground != null)
            OnHitground.Invoke();

    }

    public virtual void Action()
    {
        rigid.AddTorque(InitialTorque);
        rigid.AddForce(InitialForce);

        timerframe = (int)FallHeight * STANDARDFRAMINGTIME;
    }

    protected virtual void StopMoveing()
    {
        rigid.angularDrag = 10f;
        rigid.gravityScale = 0;
        rigid.velocity = Vector3.zero;

        enabled = false;
    }
}

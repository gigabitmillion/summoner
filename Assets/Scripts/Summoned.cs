using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Summoned : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private PoolManager poolManager;
    private SummonedGenerator summonedGenerator;

    private Rigidbody2D myRigidBody;

    public int summonedNo;
    private float randomSpeed;
    private float firstSpeed  =    100f; // 初速
    private float maxVelocity =     10f; // 最大速度
    private float minVelocity =      1f; // 最小速度
    private float addForceValue =   50f; // 加える力

    private float addForceValueAdjusted; //バハムートスピード調整用
    private float addVelocityAdjusted;   //バハムートスピード調整用

    //Physics MaterialのBouncinessが0.5の為、衝突時に常に速度が半分になる

    private Transform thisT;

    void OnEnable()
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (poolManager==null) poolManager = PoolManager.Instance;

        if (myRigidBody==null) myRigidBody = this.gameObject.GetComponent<Rigidbody2D>();

        if (thisT==null) thisT = this.transform;

        //if (summonedNo == 11) SetAdjusted();

        StartCoroutine(AddInitialVelocity());
    }

    private IEnumerator AddInitialVelocity()
    {
        yield return saveLoadManager.wait5;

        /*
        if (summonedNo == 11) //バハムートなら
        {
            float addRandom = 0f;
            switch(saveLoadManager.LoadBahamutSpeedLv())
            {
                case 0: addRandom = 0f;  break;
                case 1: addRandom = 10f; break;
                case 2: addRandom = 30f; break;
                case 3: addRandom = 50f; break;
            }
            randomSpeed = Random.Range(addForceValue + addRandom, firstSpeed + addRandom);
        }
        else
        {
            randomSpeed = Random.Range(addForceValue, firstSpeed);
        }
        */

        randomSpeed = Random.Range(addForceValue, firstSpeed);
        Vector2 force = new Vector2(randomSpeed, firstSpeed);
        myRigidBody.AddForce(force);
    }

    public void SetSummoned(int num, SummonedGenerator summonedGene)
    {
        summonedGenerator = summonedGene;
        num = summonedNo;
    }

    public void ReturnToPoolSummonObj()
    {
        poolManager.ReturnSummonToPool(this.gameObject, thisT);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckAndApplyForce();
    }

    private void CheckAndApplyForce()
    {
        Vector2 velocity = myRigidBody.velocity;

        //速度が最小値未満の場合、加速
        //速度が最大値を超えていない場合、ランダムな力で加速

        // X軸に対する処理
        if (Mathf.Abs(velocity.x) < minVelocity) myRigidBody.AddForce(new Vector2(addForceValue * Mathf.Sign(velocity.x), 0));
        else if (Mathf.Abs(velocity.x) < maxVelocity) myRigidBody.AddForce(new Vector2(Random.Range(addForceValue / 10, addForceValue), 0));

        // Y軸に対する処理
        if (Mathf.Abs(velocity.y) < minVelocity) myRigidBody.AddForce(new Vector2(0, addForceValue * Mathf.Sign(velocity.y)));
        else if (Mathf.Abs(velocity.y) < maxVelocity) myRigidBody.AddForce(new Vector2(0, Random.Range(addForceValue / 10, addForceValue)));

        /*
        if (summonedNo == 11) //バハムートなら
        {
            // X軸に対する処理
            if (Mathf.Abs(velocity.x) < minVelocity+addVelocityAdjusted) myRigidBody.AddForce(new Vector2(addForceValue+ addForceValueAdjusted * Mathf.Sign(velocity.x), 0));
            else if (Mathf.Abs(velocity.x) < maxVelocity+addVelocityAdjusted) myRigidBody.AddForce(new Vector2(Random.Range(-addForceValueAdjusted, addForceValue+addForceValueAdjusted), 0));

            // Y軸に対する処理
            if (Mathf.Abs(velocity.y) < minVelocity+addVelocityAdjusted) myRigidBody.AddForce(new Vector2(0, addForceValue+addForceValueAdjusted * Mathf.Sign(velocity.y)));
            else if (Mathf.Abs(velocity.y) < maxVelocity+addVelocityAdjusted) myRigidBody.AddForce(new Vector2(0, Random.Range(-addForceValueAdjusted, addForceValue+addForceValueAdjusted)));
        }
        else
        {
            // X軸に対する処理
            if (Mathf.Abs(velocity.x) < minVelocity) myRigidBody.AddForce(new Vector2(addForceValue * Mathf.Sign(velocity.x), 0));
            else if (Mathf.Abs(velocity.x) < maxVelocity) myRigidBody.AddForce(new Vector2(Random.Range(addForceValue / 10, addForceValue), 0));

            // Y軸に対する処理
            if (Mathf.Abs(velocity.y) < minVelocity) myRigidBody.AddForce(new Vector2(0, addForceValue * Mathf.Sign(velocity.y)));
            else if (Mathf.Abs(velocity.y) < maxVelocity) myRigidBody.AddForce(new Vector2(0, Random.Range(addForceValue / 10, addForceValue)));
        }
        */
    }

    /*
    private void SetAdjusted()
    {
        switch(saveLoadManager.LoadBahamutSpeedLv())
        {
            case 0: addForceValueAdjusted = 5f;  addVelocityAdjusted = 0f; break;
            case 1: addForceValueAdjusted = 15f; addVelocityAdjusted = 1f; break;
            case 2: addForceValueAdjusted = 25f; addVelocityAdjusted = 2f; break;
            case 3: addForceValueAdjusted = 40f; addVelocityAdjusted = 3f; break;
        }
    }
    */
}
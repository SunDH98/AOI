/*******************************************************************************************************************************************************************************************************************************************************
**       Copyright (c) 2021 All Rights Reserved.
**       CLR版本： 4.0.30319.42000
**       机器名称：DESKTOP-OJ9FLG9
**       唯一标识：08c3d66b-ffc1-478a-879a-d272ac744eab
**       创建人：  DingHW
**       电子邮箱：496407151@qq.com
**       创建时间：2021/3/28 23:17:10
**       描述：
*=======================================================================================================================================================================================================================================================
*修改标记
*修改时间：time
*修改人： username
*版本号： V1.0.0.0
*描述：
*************************************************************************************************************************************************************************************************************************************************************/



using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

public class PrcoessQueue<T>
{
    /// <summary>
    /// 队列
    /// </summary>
    private BlockingCollection<T> _queue;

    /// <summary>
    /// 元素处理事件
    /// </summary>
    public Action<T> ItemProcess;

    /// <summary>
    /// 队列处理完成事件
    /// </summary>
    public Action FinishEvent;

    private int threadNum = 3;

    public int ThreadNum
    {
        get
        {
            return threadNum;
        }

        set
        {
            threadNum = value;
        }
    }

    int finishThread = 0;

    bool isRunning = false;

    public bool IsFinished { get { return !isRunning; } }

    CancellationTokenSource cts = new CancellationTokenSource();


    public PrcoessQueue()
    {
        _queue = new BlockingCollection<T>();
    }

    public PrcoessQueue(int threadNum)
    {
        _queue = new BlockingCollection<T>();
        this.threadNum = threadNum;
    }


    /// <summary>
    /// 添加队列完成，一定要执行
    /// </summary>
    public void FinishAdd()
    {
        _queue.CompleteAdding();

        
    }


    public void Enqueue(T items)
    {
        //if (items == null)
        //{
        //    throw new ArgumentException("items");
        //}

        if(_queue.IsAddingCompleted && !_queue.IsCompleted)
        {
            throw new Exception("项目还没有处理完成，就添加数据，报错");
        }
        else if(_queue.IsAddingCompleted )
        {
            _queue = new BlockingCollection<T>(); //如果队列已经完成，则新建队列
        }


        _queue.Add(items);

        if (!isRunning)
        {
            Start();
            isRunning = true;
        }
    }


    private void Start()
    {
        finishThread = 0;

        for (int i = 0; i < ThreadNum; i++)
        {
            //开启处理线程
            Thread cThread = new Thread(() =>
             {
                 try
                 {
                     foreach (var item in _queue.GetConsumingEnumerable(cts.Token))
                     {
                         if (ItemProcess != null) ItemProcess(item);
                     }
                 }
                 catch (Exception)
                 {
                     Console.WriteLine("catch a except");
                 }


                 //原子操作+
                 Interlocked.Add(ref finishThread, 1);

                 //当处理完成线程数等于总线程数时，所有数据处理完成
                 if (finishThread >= ThreadNum)
                 {
                     if (FinishEvent != null)
                     {
                         isRunning = false;

                         FinishEvent();
                     }
                 }

             });

            cThread.Name = "队列处理线程" + i.ToString();
            cThread.IsBackground = true;
            cThread.Start();
        }
    }


    /// <summary>
    /// 停止处理
    /// </summary>
    public void StopProcess()
    {


        //cts.Cancel();//触发异常，跳出循环，但是并不清理集合数据

        try
        {
            //清理集合所有数据
            T a;
            while (_queue.TryTake(out a))
            {
                _queue.Take();
            }
        }
        catch (Exception)
        {

            //throw;
        }
    }


}

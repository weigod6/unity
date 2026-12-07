using System;
using GiantMoment.Tests;
public static class CoreTestMain
{
    public static int Main()
    {
        int total=0,failed=0;
        CoreChecks.Run((name,ok)=>{total++;if(!ok)failed++;Console.WriteLine((ok?"PASS ":"FAIL ")+name);});
        Console.WriteLine("CHECKS "+total+"; FAILED "+failed);
        return failed==0?0:1;
    }
}

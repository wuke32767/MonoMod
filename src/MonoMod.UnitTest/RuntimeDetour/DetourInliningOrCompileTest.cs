#pragma warning disable xUnit1013 // Public method should be marked as test

extern alias New;

using MonoMod.Core;
using MonoMod.Core.Platforms;
using MonoMod.Utils;
using New::MonoMod.RuntimeDetour;
using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MonoMod.UnitTest;

class RuntimeILVerifier : IExternalILVerifier
{
    public static object Lockable = new();
    public void Verify(DynamicMethodDefinition dmd, MethodBase method)
    {
        // it is always valid, obviously.
        //// the easiest way:
        //PlatformTriple.Current.Compile(dmd.Generate());
    }
}

[Collection("RuntimeDetour")]
public class DetourInliningOrCompileTest(ITestOutputHelper helper) : TestBase(helper)
{
    private bool DidNothing = true;

    [Fact]
    public void TestNoInlining()
    {
        lock (RuntimeILVerifier.Lockable)
        {
            try
            {
                Switches.SetSwitchValue(Switches.ILVerifier, typeof(RuntimeILVerifier).FullName);
                DidNothing = true;
                DoNothing();
                Assert.True(DidNothing);

                using var h = new ILHook(typeof(DetourInliningOrCompileTest).GetMethod("Target"), il => { });
                // at the moment eoc<Target> should not be compiled
                // Target may have been compiled, but we don't care and can't
                // that's why this hook is not disposed

                using (var i = new Hook(
                    typeof(DetourInliningOrCompileTest).GetMethod("DoNothing"),
                    new Action<DetourInliningOrCompileTest>(self => DidNothing = false)
                ))
                {
                    DidNothing = true;
                    Target();
                    Assert.False(DidNothing);
                }

                DidNothing = true;
                Target();
                Assert.True(DidNothing);
            }
            finally
            {
                Switches.SetSwitchValue(Switches.ILVerifier, null);
            }
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public void Target()
    {
        DoNothing();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void DoNothing()
    {

    }
}

[Collection("RuntimeDetour")]
public class DetourInliningOrCompileAsyncTest(ITestOutputHelper helper) : TestBase(helper)
{
    private bool DidNothing = true;

    [SkipIfNoRuntimeAsyncFact]
    public void TestNoInlining()
    {
        lock (RuntimeILVerifier.Lockable)
        {
            try
            {
                Switches.SetSwitchValue(Switches.ILVerifier, typeof(RuntimeILVerifier).FullName);
                DidNothing = true;
                _ = DoNothing();
                Assert.True(DidNothing);

                using var h = new ILHook(typeof(DetourInliningOrCompileAsyncTest).GetMethod("Target"), il => { });
                // at the moment eoc<Target> should not be compiled
                // Target may have been compiled, but we don't care and can't
                // that's why this hook is not disposed

                using (var i = new Hook(
                    typeof(DetourInliningOrCompileAsyncTest).GetMethod("DoNothing"),
                    (DetourInliningOrCompileAsyncTest self) =>
                    {
                        DidNothing = false;
                        return Task.CompletedTask;
                    }
                ))
                {
                    DidNothing = true;
                    _ = Target();
                    Assert.False(DidNothing);
                }

                DidNothing = true;
                _ = Target();
                Assert.True(DidNothing);
            }
            finally
            {
                Switches.SetSwitchValue(Switches.ILVerifier, null);
            }
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public async Task Target()
    {
        await DoNothing().ConfigureAwait(false);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task DoNothing()
    {

    }
}

//Inline is not guaranteed, after all.
//So, how to test it?
//
//[Collection("RuntimeDetour")]
//public class DetourInliningOrCompileTestMirrored(ITestOutputHelper helper) : TestBase(helper)
//{
//
//    private bool DidNothing = true;
//
//    // for some reason, hook a method will compile eoc<method> by default.
//    // if this is changed in the future, disable this test?
//#if true
//    [Fact]
//#endif
//    public void TestNoInlining()
//    {
//        DidNothing = true;
//        DoNothing();
//        Assert.True(DidNothing);
//
//        using var h = new ILHook(typeof(DetourInliningOrCompileTestMirrored).GetMethod("Target"), il => { });
//        // at the moment eoc<Target> should be compiled
//        // Target may have been compiled, but we don't care
//        // that's why we don't release this hook
//
//        using (var i = new Hook(
//            typeof(DetourInliningOrCompileTestMirrored).GetMethod("DoNothing"),
//            new Action<DetourInliningOrCompileTestMirrored>(self => DidNothing = false)
//        ))
//        {
//            DidNothing = true;
//            Target();
//            Assert.True(DidNothing);
//        }
//
//        DidNothing = true;
//        Target();
//        Assert.True(DidNothing);
//    }
//
//    [MethodImpl(MethodImplOptions.NoInlining)]
//    public void Target()
//    {
//        DoNothing();
//    }
//
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public void DoNothing()
//    {
//
//    }
//}

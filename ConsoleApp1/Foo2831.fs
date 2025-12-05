namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2831 =
    | Foo of Foo2830
    | Bar

[<RequireQualifiedAccess>]
module Foo2831 =
    let foo: Foo2831 = Foo2831.Foo Foo2830.foo

    let tryGetFoo (foo: Foo2831) : Foo2830 option =
        match foo with
        | Foo2831.Foo foo -> Some foo
        | Foo2831.Bar -> None

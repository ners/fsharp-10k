namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2832 =
    | Foo of Foo2831
    | Bar

[<RequireQualifiedAccess>]
module Foo2832 =
    let foo: Foo2832 = Foo2832.Foo Foo2831.foo

    let tryGetFoo (foo: Foo2832) : Foo2831 option =
        match foo with
        | Foo2832.Foo foo -> Some foo
        | Foo2832.Bar -> None

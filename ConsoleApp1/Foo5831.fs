namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5831 =
    | Foo of Foo5830
    | Bar

[<RequireQualifiedAccess>]
module Foo5831 =
    let foo: Foo5831 = Foo5831.Foo Foo5830.foo

    let tryGetFoo (foo: Foo5831) : Foo5830 option =
        match foo with
        | Foo5831.Foo foo -> Some foo
        | Foo5831.Bar -> None

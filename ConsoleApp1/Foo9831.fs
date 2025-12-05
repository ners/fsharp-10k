namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9831 =
    | Foo of Foo9830
    | Bar

[<RequireQualifiedAccess>]
module Foo9831 =
    let foo: Foo9831 = Foo9831.Foo Foo9830.foo

    let tryGetFoo (foo: Foo9831) : Foo9830 option =
        match foo with
        | Foo9831.Foo foo -> Some foo
        | Foo9831.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6831 =
    | Foo of Foo6830
    | Bar

[<RequireQualifiedAccess>]
module Foo6831 =
    let foo: Foo6831 = Foo6831.Foo Foo6830.foo

    let tryGetFoo (foo: Foo6831) : Foo6830 option =
        match foo with
        | Foo6831.Foo foo -> Some foo
        | Foo6831.Bar -> None

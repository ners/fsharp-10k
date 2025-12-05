namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8831 =
    | Foo of Foo8830
    | Bar

[<RequireQualifiedAccess>]
module Foo8831 =
    let foo: Foo8831 = Foo8831.Foo Foo8830.foo

    let tryGetFoo (foo: Foo8831) : Foo8830 option =
        match foo with
        | Foo8831.Foo foo -> Some foo
        | Foo8831.Bar -> None

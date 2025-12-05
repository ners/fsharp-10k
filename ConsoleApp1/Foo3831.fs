namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3831 =
    | Foo of Foo3830
    | Bar

[<RequireQualifiedAccess>]
module Foo3831 =
    let foo: Foo3831 = Foo3831.Foo Foo3830.foo

    let tryGetFoo (foo: Foo3831) : Foo3830 option =
        match foo with
        | Foo3831.Foo foo -> Some foo
        | Foo3831.Bar -> None

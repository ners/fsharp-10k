namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4831 =
    | Foo of Foo4830
    | Bar

[<RequireQualifiedAccess>]
module Foo4831 =
    let foo: Foo4831 = Foo4831.Foo Foo4830.foo

    let tryGetFoo (foo: Foo4831) : Foo4830 option =
        match foo with
        | Foo4831.Foo foo -> Some foo
        | Foo4831.Bar -> None

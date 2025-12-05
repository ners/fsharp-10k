namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3557 =
    | Foo of Foo3556
    | Bar

[<RequireQualifiedAccess>]
module Foo3557 =
    let foo: Foo3557 = Foo3557.Foo Foo3556.foo

    let tryGetFoo (foo: Foo3557) : Foo3556 option =
        match foo with
        | Foo3557.Foo foo -> Some foo
        | Foo3557.Bar -> None

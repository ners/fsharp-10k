namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3663 =
    | Foo of Foo3662
    | Bar

[<RequireQualifiedAccess>]
module Foo3663 =
    let foo: Foo3663 = Foo3663.Foo Foo3662.foo

    let tryGetFoo (foo: Foo3663) : Foo3662 option =
        match foo with
        | Foo3663.Foo foo -> Some foo
        | Foo3663.Bar -> None

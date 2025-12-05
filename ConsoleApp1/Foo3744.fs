namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3744 =
    | Foo of Foo3743
    | Bar

[<RequireQualifiedAccess>]
module Foo3744 =
    let foo: Foo3744 = Foo3744.Foo Foo3743.foo

    let tryGetFoo (foo: Foo3744) : Foo3743 option =
        match foo with
        | Foo3744.Foo foo -> Some foo
        | Foo3744.Bar -> None

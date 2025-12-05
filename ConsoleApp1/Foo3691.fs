namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3691 =
    | Foo of Foo3690
    | Bar

[<RequireQualifiedAccess>]
module Foo3691 =
    let foo: Foo3691 = Foo3691.Foo Foo3690.foo

    let tryGetFoo (foo: Foo3691) : Foo3690 option =
        match foo with
        | Foo3691.Foo foo -> Some foo
        | Foo3691.Bar -> None

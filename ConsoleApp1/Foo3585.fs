namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3585 =
    | Foo of Foo3584
    | Bar

[<RequireQualifiedAccess>]
module Foo3585 =
    let foo: Foo3585 = Foo3585.Foo Foo3584.foo

    let tryGetFoo (foo: Foo3585) : Foo3584 option =
        match foo with
        | Foo3585.Foo foo -> Some foo
        | Foo3585.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3367 =
    | Foo of Foo3366
    | Bar

[<RequireQualifiedAccess>]
module Foo3367 =
    let foo: Foo3367 = Foo3367.Foo Foo3366.foo

    let tryGetFoo (foo: Foo3367) : Foo3366 option =
        match foo with
        | Foo3367.Foo foo -> Some foo
        | Foo3367.Bar -> None

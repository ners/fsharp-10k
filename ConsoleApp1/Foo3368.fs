namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3368 =
    | Foo of Foo3367
    | Bar

[<RequireQualifiedAccess>]
module Foo3368 =
    let foo: Foo3368 = Foo3368.Foo Foo3367.foo

    let tryGetFoo (foo: Foo3368) : Foo3367 option =
        match foo with
        | Foo3368.Foo foo -> Some foo
        | Foo3368.Bar -> None

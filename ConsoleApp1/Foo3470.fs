namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3470 =
    | Foo of Foo3469
    | Bar

[<RequireQualifiedAccess>]
module Foo3470 =
    let foo: Foo3470 = Foo3470.Foo Foo3469.foo

    let tryGetFoo (foo: Foo3470) : Foo3469 option =
        match foo with
        | Foo3470.Foo foo -> Some foo
        | Foo3470.Bar -> None

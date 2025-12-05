namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2470 =
    | Foo of Foo2469
    | Bar

[<RequireQualifiedAccess>]
module Foo2470 =
    let foo: Foo2470 = Foo2470.Foo Foo2469.foo

    let tryGetFoo (foo: Foo2470) : Foo2469 option =
        match foo with
        | Foo2470.Foo foo -> Some foo
        | Foo2470.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1470 =
    | Foo of Foo1469
    | Bar

[<RequireQualifiedAccess>]
module Foo1470 =
    let foo: Foo1470 = Foo1470.Foo Foo1469.foo

    let tryGetFoo (foo: Foo1470) : Foo1469 option =
        match foo with
        | Foo1470.Foo foo -> Some foo
        | Foo1470.Bar -> None

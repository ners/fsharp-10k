namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1518 =
    | Foo of Foo1517
    | Bar

[<RequireQualifiedAccess>]
module Foo1518 =
    let foo: Foo1518 = Foo1518.Foo Foo1517.foo

    let tryGetFoo (foo: Foo1518) : Foo1517 option =
        match foo with
        | Foo1518.Foo foo -> Some foo
        | Foo1518.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1643 =
    | Foo of Foo1642
    | Bar

[<RequireQualifiedAccess>]
module Foo1643 =
    let foo: Foo1643 = Foo1643.Foo Foo1642.foo

    let tryGetFoo (foo: Foo1643) : Foo1642 option =
        match foo with
        | Foo1643.Foo foo -> Some foo
        | Foo1643.Bar -> None

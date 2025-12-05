namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1578 =
    | Foo of Foo1577
    | Bar

[<RequireQualifiedAccess>]
module Foo1578 =
    let foo: Foo1578 = Foo1578.Foo Foo1577.foo

    let tryGetFoo (foo: Foo1578) : Foo1577 option =
        match foo with
        | Foo1578.Foo foo -> Some foo
        | Foo1578.Bar -> None

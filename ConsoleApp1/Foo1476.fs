namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1476 =
    | Foo of Foo1475
    | Bar

[<RequireQualifiedAccess>]
module Foo1476 =
    let foo: Foo1476 = Foo1476.Foo Foo1475.foo

    let tryGetFoo (foo: Foo1476) : Foo1475 option =
        match foo with
        | Foo1476.Foo foo -> Some foo
        | Foo1476.Bar -> None

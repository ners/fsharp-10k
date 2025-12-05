namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1566 =
    | Foo of Foo1565
    | Bar

[<RequireQualifiedAccess>]
module Foo1566 =
    let foo: Foo1566 = Foo1566.Foo Foo1565.foo

    let tryGetFoo (foo: Foo1566) : Foo1565 option =
        match foo with
        | Foo1566.Foo foo -> Some foo
        | Foo1566.Bar -> None

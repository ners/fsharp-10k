namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1734 =
    | Foo of Foo1733
    | Bar

[<RequireQualifiedAccess>]
module Foo1734 =
    let foo: Foo1734 = Foo1734.Foo Foo1733.foo

    let tryGetFoo (foo: Foo1734) : Foo1733 option =
        match foo with
        | Foo1734.Foo foo -> Some foo
        | Foo1734.Bar -> None

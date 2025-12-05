namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1577 =
    | Foo of Foo1576
    | Bar

[<RequireQualifiedAccess>]
module Foo1577 =
    let foo: Foo1577 = Foo1577.Foo Foo1576.foo

    let tryGetFoo (foo: Foo1577) : Foo1576 option =
        match foo with
        | Foo1577.Foo foo -> Some foo
        | Foo1577.Bar -> None

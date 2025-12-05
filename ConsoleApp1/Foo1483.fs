namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1483 =
    | Foo of Foo1482
    | Bar

[<RequireQualifiedAccess>]
module Foo1483 =
    let foo: Foo1483 = Foo1483.Foo Foo1482.foo

    let tryGetFoo (foo: Foo1483) : Foo1482 option =
        match foo with
        | Foo1483.Foo foo -> Some foo
        | Foo1483.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1539 =
    | Foo of Foo1538
    | Bar

[<RequireQualifiedAccess>]
module Foo1539 =
    let foo: Foo1539 = Foo1539.Foo Foo1538.foo

    let tryGetFoo (foo: Foo1539) : Foo1538 option =
        match foo with
        | Foo1539.Foo foo -> Some foo
        | Foo1539.Bar -> None

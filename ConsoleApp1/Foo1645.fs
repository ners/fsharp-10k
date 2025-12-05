namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1645 =
    | Foo of Foo1644
    | Bar

[<RequireQualifiedAccess>]
module Foo1645 =
    let foo: Foo1645 = Foo1645.Foo Foo1644.foo

    let tryGetFoo (foo: Foo1645) : Foo1644 option =
        match foo with
        | Foo1645.Foo foo -> Some foo
        | Foo1645.Bar -> None

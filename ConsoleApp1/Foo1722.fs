namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1722 =
    | Foo of Foo1721
    | Bar

[<RequireQualifiedAccess>]
module Foo1722 =
    let foo: Foo1722 = Foo1722.Foo Foo1721.foo

    let tryGetFoo (foo: Foo1722) : Foo1721 option =
        match foo with
        | Foo1722.Foo foo -> Some foo
        | Foo1722.Bar -> None

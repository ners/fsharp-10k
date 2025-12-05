namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1805 =
    | Foo of Foo1804
    | Bar

[<RequireQualifiedAccess>]
module Foo1805 =
    let foo: Foo1805 = Foo1805.Foo Foo1804.foo

    let tryGetFoo (foo: Foo1805) : Foo1804 option =
        match foo with
        | Foo1805.Foo foo -> Some foo
        | Foo1805.Bar -> None

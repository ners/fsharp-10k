namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1806 =
    | Foo of Foo1805
    | Bar

[<RequireQualifiedAccess>]
module Foo1806 =
    let foo: Foo1806 = Foo1806.Foo Foo1805.foo

    let tryGetFoo (foo: Foo1806) : Foo1805 option =
        match foo with
        | Foo1806.Foo foo -> Some foo
        | Foo1806.Bar -> None

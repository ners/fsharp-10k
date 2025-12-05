namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1596 =
    | Foo of Foo1595
    | Bar

[<RequireQualifiedAccess>]
module Foo1596 =
    let foo: Foo1596 = Foo1596.Foo Foo1595.foo

    let tryGetFoo (foo: Foo1596) : Foo1595 option =
        match foo with
        | Foo1596.Foo foo -> Some foo
        | Foo1596.Bar -> None

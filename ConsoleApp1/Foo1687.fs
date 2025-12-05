namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1687 =
    | Foo of Foo1686
    | Bar

[<RequireQualifiedAccess>]
module Foo1687 =
    let foo: Foo1687 = Foo1687.Foo Foo1686.foo

    let tryGetFoo (foo: Foo1687) : Foo1686 option =
        match foo with
        | Foo1687.Foo foo -> Some foo
        | Foo1687.Bar -> None

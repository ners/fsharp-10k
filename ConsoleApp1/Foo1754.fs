namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1754 =
    | Foo of Foo1753
    | Bar

[<RequireQualifiedAccess>]
module Foo1754 =
    let foo: Foo1754 = Foo1754.Foo Foo1753.foo

    let tryGetFoo (foo: Foo1754) : Foo1753 option =
        match foo with
        | Foo1754.Foo foo -> Some foo
        | Foo1754.Bar -> None

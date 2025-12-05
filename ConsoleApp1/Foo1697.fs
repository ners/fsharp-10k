namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1697 =
    | Foo of Foo1696
    | Bar

[<RequireQualifiedAccess>]
module Foo1697 =
    let foo: Foo1697 = Foo1697.Foo Foo1696.foo

    let tryGetFoo (foo: Foo1697) : Foo1696 option =
        match foo with
        | Foo1697.Foo foo -> Some foo
        | Foo1697.Bar -> None

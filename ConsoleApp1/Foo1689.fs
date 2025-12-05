namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1689 =
    | Foo of Foo1688
    | Bar

[<RequireQualifiedAccess>]
module Foo1689 =
    let foo: Foo1689 = Foo1689.Foo Foo1688.foo

    let tryGetFoo (foo: Foo1689) : Foo1688 option =
        match foo with
        | Foo1689.Foo foo -> Some foo
        | Foo1689.Bar -> None

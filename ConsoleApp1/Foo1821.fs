namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1821 =
    | Foo of Foo1820
    | Bar

[<RequireQualifiedAccess>]
module Foo1821 =
    let foo: Foo1821 = Foo1821.Foo Foo1820.foo

    let tryGetFoo (foo: Foo1821) : Foo1820 option =
        match foo with
        | Foo1821.Foo foo -> Some foo
        | Foo1821.Bar -> None

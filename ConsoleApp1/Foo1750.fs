namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1750 =
    | Foo of Foo1749
    | Bar

[<RequireQualifiedAccess>]
module Foo1750 =
    let foo: Foo1750 = Foo1750.Foo Foo1749.foo

    let tryGetFoo (foo: Foo1750) : Foo1749 option =
        match foo with
        | Foo1750.Foo foo -> Some foo
        | Foo1750.Bar -> None

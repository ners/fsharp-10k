namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1764 =
    | Foo of Foo1763
    | Bar

[<RequireQualifiedAccess>]
module Foo1764 =
    let foo: Foo1764 = Foo1764.Foo Foo1763.foo

    let tryGetFoo (foo: Foo1764) : Foo1763 option =
        match foo with
        | Foo1764.Foo foo -> Some foo
        | Foo1764.Bar -> None

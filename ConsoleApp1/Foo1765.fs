namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1765 =
    | Foo of Foo1764
    | Bar

[<RequireQualifiedAccess>]
module Foo1765 =
    let foo: Foo1765 = Foo1765.Foo Foo1764.foo

    let tryGetFoo (foo: Foo1765) : Foo1764 option =
        match foo with
        | Foo1765.Foo foo -> Some foo
        | Foo1765.Bar -> None

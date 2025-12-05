namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1586 =
    | Foo of Foo1585
    | Bar

[<RequireQualifiedAccess>]
module Foo1586 =
    let foo: Foo1586 = Foo1586.Foo Foo1585.foo

    let tryGetFoo (foo: Foo1586) : Foo1585 option =
        match foo with
        | Foo1586.Foo foo -> Some foo
        | Foo1586.Bar -> None

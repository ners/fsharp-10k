namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3253 =
    | Foo of Foo3252
    | Bar

[<RequireQualifiedAccess>]
module Foo3253 =
    let foo: Foo3253 = Foo3253.Foo Foo3252.foo

    let tryGetFoo (foo: Foo3253) : Foo3252 option =
        match foo with
        | Foo3253.Foo foo -> Some foo
        | Foo3253.Bar -> None

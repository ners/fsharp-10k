namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2493 =
    | Foo of Foo2492
    | Bar

[<RequireQualifiedAccess>]
module Foo2493 =
    let foo: Foo2493 = Foo2493.Foo Foo2492.foo

    let tryGetFoo (foo: Foo2493) : Foo2492 option =
        match foo with
        | Foo2493.Foo foo -> Some foo
        | Foo2493.Bar -> None

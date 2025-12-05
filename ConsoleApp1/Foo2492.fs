namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2492 =
    | Foo of Foo2491
    | Bar

[<RequireQualifiedAccess>]
module Foo2492 =
    let foo: Foo2492 = Foo2492.Foo Foo2491.foo

    let tryGetFoo (foo: Foo2492) : Foo2491 option =
        match foo with
        | Foo2492.Foo foo -> Some foo
        | Foo2492.Bar -> None

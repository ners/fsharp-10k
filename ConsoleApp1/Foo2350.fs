namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2350 =
    | Foo of Foo2349
    | Bar

[<RequireQualifiedAccess>]
module Foo2350 =
    let foo: Foo2350 = Foo2350.Foo Foo2349.foo

    let tryGetFoo (foo: Foo2350) : Foo2349 option =
        match foo with
        | Foo2350.Foo foo -> Some foo
        | Foo2350.Bar -> None

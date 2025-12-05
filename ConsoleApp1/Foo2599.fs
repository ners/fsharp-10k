namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2599 =
    | Foo of Foo2598
    | Bar

[<RequireQualifiedAccess>]
module Foo2599 =
    let foo: Foo2599 = Foo2599.Foo Foo2598.foo

    let tryGetFoo (foo: Foo2599) : Foo2598 option =
        match foo with
        | Foo2599.Foo foo -> Some foo
        | Foo2599.Bar -> None

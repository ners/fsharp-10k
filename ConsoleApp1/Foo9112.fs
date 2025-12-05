namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9112 =
    | Foo of Foo9111
    | Bar

[<RequireQualifiedAccess>]
module Foo9112 =
    let foo: Foo9112 = Foo9112.Foo Foo9111.foo

    let tryGetFoo (foo: Foo9112) : Foo9111 option =
        match foo with
        | Foo9112.Foo foo -> Some foo
        | Foo9112.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9728 =
    | Foo of Foo9727
    | Bar

[<RequireQualifiedAccess>]
module Foo9728 =
    let foo: Foo9728 = Foo9728.Foo Foo9727.foo

    let tryGetFoo (foo: Foo9728) : Foo9727 option =
        match foo with
        | Foo9728.Foo foo -> Some foo
        | Foo9728.Bar -> None

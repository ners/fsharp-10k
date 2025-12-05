namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9279 =
    | Foo of Foo9278
    | Bar

[<RequireQualifiedAccess>]
module Foo9279 =
    let foo: Foo9279 = Foo9279.Foo Foo9278.foo

    let tryGetFoo (foo: Foo9279) : Foo9278 option =
        match foo with
        | Foo9279.Foo foo -> Some foo
        | Foo9279.Bar -> None

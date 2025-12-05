namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9448 =
    | Foo of Foo9447
    | Bar

[<RequireQualifiedAccess>]
module Foo9448 =
    let foo: Foo9448 = Foo9448.Foo Foo9447.foo

    let tryGetFoo (foo: Foo9448) : Foo9447 option =
        match foo with
        | Foo9448.Foo foo -> Some foo
        | Foo9448.Bar -> None

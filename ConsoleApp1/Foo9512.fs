namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9512 =
    | Foo of Foo9511
    | Bar

[<RequireQualifiedAccess>]
module Foo9512 =
    let foo: Foo9512 = Foo9512.Foo Foo9511.foo

    let tryGetFoo (foo: Foo9512) : Foo9511 option =
        match foo with
        | Foo9512.Foo foo -> Some foo
        | Foo9512.Bar -> None

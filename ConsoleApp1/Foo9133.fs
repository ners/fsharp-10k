namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9133 =
    | Foo of Foo9132
    | Bar

[<RequireQualifiedAccess>]
module Foo9133 =
    let foo: Foo9133 = Foo9133.Foo Foo9132.foo

    let tryGetFoo (foo: Foo9133) : Foo9132 option =
        match foo with
        | Foo9133.Foo foo -> Some foo
        | Foo9133.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9558 =
    | Foo of Foo9557
    | Bar

[<RequireQualifiedAccess>]
module Foo9558 =
    let foo: Foo9558 = Foo9558.Foo Foo9557.foo

    let tryGetFoo (foo: Foo9558) : Foo9557 option =
        match foo with
        | Foo9558.Foo foo -> Some foo
        | Foo9558.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9736 =
    | Foo of Foo9735
    | Bar

[<RequireQualifiedAccess>]
module Foo9736 =
    let foo: Foo9736 = Foo9736.Foo Foo9735.foo

    let tryGetFoo (foo: Foo9736) : Foo9735 option =
        match foo with
        | Foo9736.Foo foo -> Some foo
        | Foo9736.Bar -> None

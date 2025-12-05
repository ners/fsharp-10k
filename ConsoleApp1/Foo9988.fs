namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9988 =
    | Foo of Foo9987
    | Bar

[<RequireQualifiedAccess>]
module Foo9988 =
    let foo: Foo9988 = Foo9988.Foo Foo9987.foo

    let tryGetFoo (foo: Foo9988) : Foo9987 option =
        match foo with
        | Foo9988.Foo foo -> Some foo
        | Foo9988.Bar -> None

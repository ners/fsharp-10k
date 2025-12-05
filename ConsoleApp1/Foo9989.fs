namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9989 =
    | Foo of Foo9988
    | Bar

[<RequireQualifiedAccess>]
module Foo9989 =
    let foo: Foo9989 = Foo9989.Foo Foo9988.foo

    let tryGetFoo (foo: Foo9989) : Foo9988 option =
        match foo with
        | Foo9989.Foo foo -> Some foo
        | Foo9989.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9111 =
    | Foo of Foo9110
    | Bar

[<RequireQualifiedAccess>]
module Foo9111 =
    let foo: Foo9111 = Foo9111.Foo Foo9110.foo

    let tryGetFoo (foo: Foo9111) : Foo9110 option =
        match foo with
        | Foo9111.Foo foo -> Some foo
        | Foo9111.Bar -> None

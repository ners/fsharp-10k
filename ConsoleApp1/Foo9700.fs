namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9700 =
    | Foo of Foo9699
    | Bar

[<RequireQualifiedAccess>]
module Foo9700 =
    let foo: Foo9700 = Foo9700.Foo Foo9699.foo

    let tryGetFoo (foo: Foo9700) : Foo9699 option =
        match foo with
        | Foo9700.Foo foo -> Some foo
        | Foo9700.Bar -> None

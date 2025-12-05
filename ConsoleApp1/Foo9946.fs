namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9946 =
    | Foo of Foo9945
    | Bar

[<RequireQualifiedAccess>]
module Foo9946 =
    let foo: Foo9946 = Foo9946.Foo Foo9945.foo

    let tryGetFoo (foo: Foo9946) : Foo9945 option =
        match foo with
        | Foo9946.Foo foo -> Some foo
        | Foo9946.Bar -> None

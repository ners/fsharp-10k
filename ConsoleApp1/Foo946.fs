namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo946 =
    | Foo of Foo945
    | Bar

[<RequireQualifiedAccess>]
module Foo946 =
    let foo: Foo946 = Foo946.Foo Foo945.foo

    let tryGetFoo (foo: Foo946) : Foo945 option =
        match foo with
        | Foo946.Foo foo -> Some foo
        | Foo946.Bar -> None

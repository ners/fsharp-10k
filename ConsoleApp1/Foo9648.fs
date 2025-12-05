namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9648 =
    | Foo of Foo9647
    | Bar

[<RequireQualifiedAccess>]
module Foo9648 =
    let foo: Foo9648 = Foo9648.Foo Foo9647.foo

    let tryGetFoo (foo: Foo9648) : Foo9647 option =
        match foo with
        | Foo9648.Foo foo -> Some foo
        | Foo9648.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9624 =
    | Foo of Foo9623
    | Bar

[<RequireQualifiedAccess>]
module Foo9624 =
    let foo: Foo9624 = Foo9624.Foo Foo9623.foo

    let tryGetFoo (foo: Foo9624) : Foo9623 option =
        match foo with
        | Foo9624.Foo foo -> Some foo
        | Foo9624.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9455 =
    | Foo of Foo9454
    | Bar

[<RequireQualifiedAccess>]
module Foo9455 =
    let foo: Foo9455 = Foo9455.Foo Foo9454.foo

    let tryGetFoo (foo: Foo9455) : Foo9454 option =
        match foo with
        | Foo9455.Foo foo -> Some foo
        | Foo9455.Bar -> None

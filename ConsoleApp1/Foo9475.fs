namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9475 =
    | Foo of Foo9474
    | Bar

[<RequireQualifiedAccess>]
module Foo9475 =
    let foo: Foo9475 = Foo9475.Foo Foo9474.foo

    let tryGetFoo (foo: Foo9475) : Foo9474 option =
        match foo with
        | Foo9475.Foo foo -> Some foo
        | Foo9475.Bar -> None

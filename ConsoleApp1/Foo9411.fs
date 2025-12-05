namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9411 =
    | Foo of Foo9410
    | Bar

[<RequireQualifiedAccess>]
module Foo9411 =
    let foo: Foo9411 = Foo9411.Foo Foo9410.foo

    let tryGetFoo (foo: Foo9411) : Foo9410 option =
        match foo with
        | Foo9411.Foo foo -> Some foo
        | Foo9411.Bar -> None

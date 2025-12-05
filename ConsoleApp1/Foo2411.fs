namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2411 =
    | Foo of Foo2410
    | Bar

[<RequireQualifiedAccess>]
module Foo2411 =
    let foo: Foo2411 = Foo2411.Foo Foo2410.foo

    let tryGetFoo (foo: Foo2411) : Foo2410 option =
        match foo with
        | Foo2411.Foo foo -> Some foo
        | Foo2411.Bar -> None

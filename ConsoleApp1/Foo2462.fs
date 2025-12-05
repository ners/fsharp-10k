namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2462 =
    | Foo of Foo2461
    | Bar

[<RequireQualifiedAccess>]
module Foo2462 =
    let foo: Foo2462 = Foo2462.Foo Foo2461.foo

    let tryGetFoo (foo: Foo2462) : Foo2461 option =
        match foo with
        | Foo2462.Foo foo -> Some foo
        | Foo2462.Bar -> None

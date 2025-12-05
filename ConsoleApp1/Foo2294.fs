namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2294 =
    | Foo of Foo2293
    | Bar

[<RequireQualifiedAccess>]
module Foo2294 =
    let foo: Foo2294 = Foo2294.Foo Foo2293.foo

    let tryGetFoo (foo: Foo2294) : Foo2293 option =
        match foo with
        | Foo2294.Foo foo -> Some foo
        | Foo2294.Bar -> None

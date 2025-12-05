namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2461 =
    | Foo of Foo2460
    | Bar

[<RequireQualifiedAccess>]
module Foo2461 =
    let foo: Foo2461 = Foo2461.Foo Foo2460.foo

    let tryGetFoo (foo: Foo2461) : Foo2460 option =
        match foo with
        | Foo2461.Foo foo -> Some foo
        | Foo2461.Bar -> None

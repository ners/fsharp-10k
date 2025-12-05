namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2586 =
    | Foo of Foo2585
    | Bar

[<RequireQualifiedAccess>]
module Foo2586 =
    let foo: Foo2586 = Foo2586.Foo Foo2585.foo

    let tryGetFoo (foo: Foo2586) : Foo2585 option =
        match foo with
        | Foo2586.Foo foo -> Some foo
        | Foo2586.Bar -> None

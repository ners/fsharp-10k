namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2482 =
    | Foo of Foo2481
    | Bar

[<RequireQualifiedAccess>]
module Foo2482 =
    let foo: Foo2482 = Foo2482.Foo Foo2481.foo

    let tryGetFoo (foo: Foo2482) : Foo2481 option =
        match foo with
        | Foo2482.Foo foo -> Some foo
        | Foo2482.Bar -> None

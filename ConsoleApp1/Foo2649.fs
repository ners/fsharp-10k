namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2649 =
    | Foo of Foo2648
    | Bar

[<RequireQualifiedAccess>]
module Foo2649 =
    let foo: Foo2649 = Foo2649.Foo Foo2648.foo

    let tryGetFoo (foo: Foo2649) : Foo2648 option =
        match foo with
        | Foo2649.Foo foo -> Some foo
        | Foo2649.Bar -> None

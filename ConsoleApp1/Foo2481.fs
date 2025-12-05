namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2481 =
    | Foo of Foo2480
    | Bar

[<RequireQualifiedAccess>]
module Foo2481 =
    let foo: Foo2481 = Foo2481.Foo Foo2480.foo

    let tryGetFoo (foo: Foo2481) : Foo2480 option =
        match foo with
        | Foo2481.Foo foo -> Some foo
        | Foo2481.Bar -> None

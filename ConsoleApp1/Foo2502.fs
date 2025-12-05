namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2502 =
    | Foo of Foo2501
    | Bar

[<RequireQualifiedAccess>]
module Foo2502 =
    let foo: Foo2502 = Foo2502.Foo Foo2501.foo

    let tryGetFoo (foo: Foo2502) : Foo2501 option =
        match foo with
        | Foo2502.Foo foo -> Some foo
        | Foo2502.Bar -> None

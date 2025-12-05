namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2537 =
    | Foo of Foo2536
    | Bar

[<RequireQualifiedAccess>]
module Foo2537 =
    let foo: Foo2537 = Foo2537.Foo Foo2536.foo

    let tryGetFoo (foo: Foo2537) : Foo2536 option =
        match foo with
        | Foo2537.Foo foo -> Some foo
        | Foo2537.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2517 =
    | Foo of Foo2516
    | Bar

[<RequireQualifiedAccess>]
module Foo2517 =
    let foo: Foo2517 = Foo2517.Foo Foo2516.foo

    let tryGetFoo (foo: Foo2517) : Foo2516 option =
        match foo with
        | Foo2517.Foo foo -> Some foo
        | Foo2517.Bar -> None

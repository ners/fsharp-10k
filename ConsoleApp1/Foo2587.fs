namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2587 =
    | Foo of Foo2586
    | Bar

[<RequireQualifiedAccess>]
module Foo2587 =
    let foo: Foo2587 = Foo2587.Foo Foo2586.foo

    let tryGetFoo (foo: Foo2587) : Foo2586 option =
        match foo with
        | Foo2587.Foo foo -> Some foo
        | Foo2587.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2258 =
    | Foo of Foo2257
    | Bar

[<RequireQualifiedAccess>]
module Foo2258 =
    let foo: Foo2258 = Foo2258.Foo Foo2257.foo

    let tryGetFoo (foo: Foo2258) : Foo2257 option =
        match foo with
        | Foo2258.Foo foo -> Some foo
        | Foo2258.Bar -> None

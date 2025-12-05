namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5629 =
    | Foo of Foo5628
    | Bar

[<RequireQualifiedAccess>]
module Foo5629 =
    let foo: Foo5629 = Foo5629.Foo Foo5628.foo

    let tryGetFoo (foo: Foo5629) : Foo5628 option =
        match foo with
        | Foo5629.Foo foo -> Some foo
        | Foo5629.Bar -> None

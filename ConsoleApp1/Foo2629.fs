namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2629 =
    | Foo of Foo2628
    | Bar

[<RequireQualifiedAccess>]
module Foo2629 =
    let foo: Foo2629 = Foo2629.Foo Foo2628.foo

    let tryGetFoo (foo: Foo2629) : Foo2628 option =
        match foo with
        | Foo2629.Foo foo -> Some foo
        | Foo2629.Bar -> None

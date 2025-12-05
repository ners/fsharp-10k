namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2460 =
    | Foo of Foo2459
    | Bar

[<RequireQualifiedAccess>]
module Foo2460 =
    let foo: Foo2460 = Foo2460.Foo Foo2459.foo

    let tryGetFoo (foo: Foo2460) : Foo2459 option =
        match foo with
        | Foo2460.Foo foo -> Some foo
        | Foo2460.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2475 =
    | Foo of Foo2474
    | Bar

[<RequireQualifiedAccess>]
module Foo2475 =
    let foo: Foo2475 = Foo2475.Foo Foo2474.foo

    let tryGetFoo (foo: Foo2475) : Foo2474 option =
        match foo with
        | Foo2475.Foo foo -> Some foo
        | Foo2475.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2459 =
    | Foo of Foo2458
    | Bar

[<RequireQualifiedAccess>]
module Foo2459 =
    let foo: Foo2459 = Foo2459.Foo Foo2458.foo

    let tryGetFoo (foo: Foo2459) : Foo2458 option =
        match foo with
        | Foo2459.Foo foo -> Some foo
        | Foo2459.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2496 =
    | Foo of Foo2495
    | Bar

[<RequireQualifiedAccess>]
module Foo2496 =
    let foo: Foo2496 = Foo2496.Foo Foo2495.foo

    let tryGetFoo (foo: Foo2496) : Foo2495 option =
        match foo with
        | Foo2496.Foo foo -> Some foo
        | Foo2496.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2640 =
    | Foo of Foo2639
    | Bar

[<RequireQualifiedAccess>]
module Foo2640 =
    let foo: Foo2640 = Foo2640.Foo Foo2639.foo

    let tryGetFoo (foo: Foo2640) : Foo2639 option =
        match foo with
        | Foo2640.Foo foo -> Some foo
        | Foo2640.Bar -> None

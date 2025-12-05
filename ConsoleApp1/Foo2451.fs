namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2451 =
    | Foo of Foo2450
    | Bar

[<RequireQualifiedAccess>]
module Foo2451 =
    let foo: Foo2451 = Foo2451.Foo Foo2450.foo

    let tryGetFoo (foo: Foo2451) : Foo2450 option =
        match foo with
        | Foo2451.Foo foo -> Some foo
        | Foo2451.Bar -> None

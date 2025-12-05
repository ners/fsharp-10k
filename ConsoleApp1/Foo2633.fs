namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2633 =
    | Foo of Foo2632
    | Bar

[<RequireQualifiedAccess>]
module Foo2633 =
    let foo: Foo2633 = Foo2633.Foo Foo2632.foo

    let tryGetFoo (foo: Foo2633) : Foo2632 option =
        match foo with
        | Foo2633.Foo foo -> Some foo
        | Foo2633.Bar -> None

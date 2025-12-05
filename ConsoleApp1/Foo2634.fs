namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2634 =
    | Foo of Foo2633
    | Bar

[<RequireQualifiedAccess>]
module Foo2634 =
    let foo: Foo2634 = Foo2634.Foo Foo2633.foo

    let tryGetFoo (foo: Foo2634) : Foo2633 option =
        match foo with
        | Foo2634.Foo foo -> Some foo
        | Foo2634.Bar -> None

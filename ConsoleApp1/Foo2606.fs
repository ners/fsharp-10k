namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2606 =
    | Foo of Foo2605
    | Bar

[<RequireQualifiedAccess>]
module Foo2606 =
    let foo: Foo2606 = Foo2606.Foo Foo2605.foo

    let tryGetFoo (foo: Foo2606) : Foo2605 option =
        match foo with
        | Foo2606.Foo foo -> Some foo
        | Foo2606.Bar -> None

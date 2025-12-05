namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1629 =
    | Foo of Foo1628
    | Bar

[<RequireQualifiedAccess>]
module Foo1629 =
    let foo: Foo1629 = Foo1629.Foo Foo1628.foo

    let tryGetFoo (foo: Foo1629) : Foo1628 option =
        match foo with
        | Foo1629.Foo foo -> Some foo
        | Foo1629.Bar -> None

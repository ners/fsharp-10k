namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1709 =
    | Foo of Foo1708
    | Bar

[<RequireQualifiedAccess>]
module Foo1709 =
    let foo: Foo1709 = Foo1709.Foo Foo1708.foo

    let tryGetFoo (foo: Foo1709) : Foo1708 option =
        match foo with
        | Foo1709.Foo foo -> Some foo
        | Foo1709.Bar -> None

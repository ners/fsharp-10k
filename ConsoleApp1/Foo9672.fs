namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9672 =
    | Foo of Foo9671
    | Bar

[<RequireQualifiedAccess>]
module Foo9672 =
    let foo: Foo9672 = Foo9672.Foo Foo9671.foo

    let tryGetFoo (foo: Foo9672) : Foo9671 option =
        match foo with
        | Foo9672.Foo foo -> Some foo
        | Foo9672.Bar -> None

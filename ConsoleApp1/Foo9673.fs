namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9673 =
    | Foo of Foo9672
    | Bar

[<RequireQualifiedAccess>]
module Foo9673 =
    let foo: Foo9673 = Foo9673.Foo Foo9672.foo

    let tryGetFoo (foo: Foo9673) : Foo9672 option =
        match foo with
        | Foo9673.Foo foo -> Some foo
        | Foo9673.Bar -> None

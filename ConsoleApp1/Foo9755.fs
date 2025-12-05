namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9755 =
    | Foo of Foo9754
    | Bar

[<RequireQualifiedAccess>]
module Foo9755 =
    let foo: Foo9755 = Foo9755.Foo Foo9754.foo

    let tryGetFoo (foo: Foo9755) : Foo9754 option =
        match foo with
        | Foo9755.Foo foo -> Some foo
        | Foo9755.Bar -> None

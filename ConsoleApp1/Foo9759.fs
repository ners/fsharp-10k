namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9759 =
    | Foo of Foo9758
    | Bar

[<RequireQualifiedAccess>]
module Foo9759 =
    let foo: Foo9759 = Foo9759.Foo Foo9758.foo

    let tryGetFoo (foo: Foo9759) : Foo9758 option =
        match foo with
        | Foo9759.Foo foo -> Some foo
        | Foo9759.Bar -> None

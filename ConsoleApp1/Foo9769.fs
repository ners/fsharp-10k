namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9769 =
    | Foo of Foo9768
    | Bar

[<RequireQualifiedAccess>]
module Foo9769 =
    let foo: Foo9769 = Foo9769.Foo Foo9768.foo

    let tryGetFoo (foo: Foo9769) : Foo9768 option =
        match foo with
        | Foo9769.Foo foo -> Some foo
        | Foo9769.Bar -> None

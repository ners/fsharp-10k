namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9830 =
    | Foo of Foo9829
    | Bar

[<RequireQualifiedAccess>]
module Foo9830 =
    let foo: Foo9830 = Foo9830.Foo Foo9829.foo

    let tryGetFoo (foo: Foo9830) : Foo9829 option =
        match foo with
        | Foo9830.Foo foo -> Some foo
        | Foo9830.Bar -> None

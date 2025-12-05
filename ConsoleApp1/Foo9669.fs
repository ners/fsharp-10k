namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9669 =
    | Foo of Foo9668
    | Bar

[<RequireQualifiedAccess>]
module Foo9669 =
    let foo: Foo9669 = Foo9669.Foo Foo9668.foo

    let tryGetFoo (foo: Foo9669) : Foo9668 option =
        match foo with
        | Foo9669.Foo foo -> Some foo
        | Foo9669.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9880 =
    | Foo of Foo9879
    | Bar

[<RequireQualifiedAccess>]
module Foo9880 =
    let foo: Foo9880 = Foo9880.Foo Foo9879.foo

    let tryGetFoo (foo: Foo9880) : Foo9879 option =
        match foo with
        | Foo9880.Foo foo -> Some foo
        | Foo9880.Bar -> None

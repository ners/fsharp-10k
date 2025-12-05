namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9848 =
    | Foo of Foo9847
    | Bar

[<RequireQualifiedAccess>]
module Foo9848 =
    let foo: Foo9848 = Foo9848.Foo Foo9847.foo

    let tryGetFoo (foo: Foo9848) : Foo9847 option =
        match foo with
        | Foo9848.Foo foo -> Some foo
        | Foo9848.Bar -> None

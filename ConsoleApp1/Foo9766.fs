namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9766 =
    | Foo of Foo9765
    | Bar

[<RequireQualifiedAccess>]
module Foo9766 =
    let foo: Foo9766 = Foo9766.Foo Foo9765.foo

    let tryGetFoo (foo: Foo9766) : Foo9765 option =
        match foo with
        | Foo9766.Foo foo -> Some foo
        | Foo9766.Bar -> None

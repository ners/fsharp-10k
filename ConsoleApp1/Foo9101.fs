namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9101 =
    | Foo of Foo9100
    | Bar

[<RequireQualifiedAccess>]
module Foo9101 =
    let foo: Foo9101 = Foo9101.Foo Foo9100.foo

    let tryGetFoo (foo: Foo9101) : Foo9100 option =
        match foo with
        | Foo9101.Foo foo -> Some foo
        | Foo9101.Bar -> None

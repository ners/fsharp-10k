namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9209 =
    | Foo of Foo9208
    | Bar

[<RequireQualifiedAccess>]
module Foo9209 =
    let foo: Foo9209 = Foo9209.Foo Foo9208.foo

    let tryGetFoo (foo: Foo9209) : Foo9208 option =
        match foo with
        | Foo9209.Foo foo -> Some foo
        | Foo9209.Bar -> None

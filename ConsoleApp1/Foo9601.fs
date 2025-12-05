namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9601 =
    | Foo of Foo9600
    | Bar

[<RequireQualifiedAccess>]
module Foo9601 =
    let foo: Foo9601 = Foo9601.Foo Foo9600.foo

    let tryGetFoo (foo: Foo9601) : Foo9600 option =
        match foo with
        | Foo9601.Foo foo -> Some foo
        | Foo9601.Bar -> None

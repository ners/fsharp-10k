namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9274 =
    | Foo of Foo9273
    | Bar

[<RequireQualifiedAccess>]
module Foo9274 =
    let foo: Foo9274 = Foo9274.Foo Foo9273.foo

    let tryGetFoo (foo: Foo9274) : Foo9273 option =
        match foo with
        | Foo9274.Foo foo -> Some foo
        | Foo9274.Bar -> None

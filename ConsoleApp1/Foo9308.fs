namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9308 =
    | Foo of Foo9307
    | Bar

[<RequireQualifiedAccess>]
module Foo9308 =
    let foo: Foo9308 = Foo9308.Foo Foo9307.foo

    let tryGetFoo (foo: Foo9308) : Foo9307 option =
        match foo with
        | Foo9308.Foo foo -> Some foo
        | Foo9308.Bar -> None

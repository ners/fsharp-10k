namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9354 =
    | Foo of Foo9353
    | Bar

[<RequireQualifiedAccess>]
module Foo9354 =
    let foo: Foo9354 = Foo9354.Foo Foo9353.foo

    let tryGetFoo (foo: Foo9354) : Foo9353 option =
        match foo with
        | Foo9354.Foo foo -> Some foo
        | Foo9354.Bar -> None

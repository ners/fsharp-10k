namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9257 =
    | Foo of Foo9256
    | Bar

[<RequireQualifiedAccess>]
module Foo9257 =
    let foo: Foo9257 = Foo9257.Foo Foo9256.foo

    let tryGetFoo (foo: Foo9257) : Foo9256 option =
        match foo with
        | Foo9257.Foo foo -> Some foo
        | Foo9257.Bar -> None

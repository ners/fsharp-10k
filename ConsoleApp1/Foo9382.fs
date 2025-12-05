namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9382 =
    | Foo of Foo9381
    | Bar

[<RequireQualifiedAccess>]
module Foo9382 =
    let foo: Foo9382 = Foo9382.Foo Foo9381.foo

    let tryGetFoo (foo: Foo9382) : Foo9381 option =
        match foo with
        | Foo9382.Foo foo -> Some foo
        | Foo9382.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9383 =
    | Foo of Foo9382
    | Bar

[<RequireQualifiedAccess>]
module Foo9383 =
    let foo: Foo9383 = Foo9383.Foo Foo9382.foo

    let tryGetFoo (foo: Foo9383) : Foo9382 option =
        match foo with
        | Foo9383.Foo foo -> Some foo
        | Foo9383.Bar -> None

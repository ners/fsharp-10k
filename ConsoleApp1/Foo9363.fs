namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9363 =
    | Foo of Foo9362
    | Bar

[<RequireQualifiedAccess>]
module Foo9363 =
    let foo: Foo9363 = Foo9363.Foo Foo9362.foo

    let tryGetFoo (foo: Foo9363) : Foo9362 option =
        match foo with
        | Foo9363.Foo foo -> Some foo
        | Foo9363.Bar -> None

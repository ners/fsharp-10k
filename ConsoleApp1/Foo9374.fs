namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9374 =
    | Foo of Foo9373
    | Bar

[<RequireQualifiedAccess>]
module Foo9374 =
    let foo: Foo9374 = Foo9374.Foo Foo9373.foo

    let tryGetFoo (foo: Foo9374) : Foo9373 option =
        match foo with
        | Foo9374.Foo foo -> Some foo
        | Foo9374.Bar -> None

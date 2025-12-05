namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9544 =
    | Foo of Foo9543
    | Bar

[<RequireQualifiedAccess>]
module Foo9544 =
    let foo: Foo9544 = Foo9544.Foo Foo9543.foo

    let tryGetFoo (foo: Foo9544) : Foo9543 option =
        match foo with
        | Foo9544.Foo foo -> Some foo
        | Foo9544.Bar -> None

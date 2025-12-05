namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9218 =
    | Foo of Foo9217
    | Bar

[<RequireQualifiedAccess>]
module Foo9218 =
    let foo: Foo9218 = Foo9218.Foo Foo9217.foo

    let tryGetFoo (foo: Foo9218) : Foo9217 option =
        match foo with
        | Foo9218.Foo foo -> Some foo
        | Foo9218.Bar -> None

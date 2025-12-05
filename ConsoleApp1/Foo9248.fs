namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9248 =
    | Foo of Foo9247
    | Bar

[<RequireQualifiedAccess>]
module Foo9248 =
    let foo: Foo9248 = Foo9248.Foo Foo9247.foo

    let tryGetFoo (foo: Foo9248) : Foo9247 option =
        match foo with
        | Foo9248.Foo foo -> Some foo
        | Foo9248.Bar -> None

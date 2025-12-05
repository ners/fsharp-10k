namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9744 =
    | Foo of Foo9743
    | Bar

[<RequireQualifiedAccess>]
module Foo9744 =
    let foo: Foo9744 = Foo9744.Foo Foo9743.foo

    let tryGetFoo (foo: Foo9744) : Foo9743 option =
        match foo with
        | Foo9744.Foo foo -> Some foo
        | Foo9744.Bar -> None

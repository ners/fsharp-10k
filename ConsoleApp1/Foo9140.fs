namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9140 =
    | Foo of Foo9139
    | Bar

[<RequireQualifiedAccess>]
module Foo9140 =
    let foo: Foo9140 = Foo9140.Foo Foo9139.foo

    let tryGetFoo (foo: Foo9140) : Foo9139 option =
        match foo with
        | Foo9140.Foo foo -> Some foo
        | Foo9140.Bar -> None

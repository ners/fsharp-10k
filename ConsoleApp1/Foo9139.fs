namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9139 =
    | Foo of Foo9138
    | Bar

[<RequireQualifiedAccess>]
module Foo9139 =
    let foo: Foo9139 = Foo9139.Foo Foo9138.foo

    let tryGetFoo (foo: Foo9139) : Foo9138 option =
        match foo with
        | Foo9139.Foo foo -> Some foo
        | Foo9139.Bar -> None

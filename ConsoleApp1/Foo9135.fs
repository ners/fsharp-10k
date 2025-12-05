namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9135 =
    | Foo of Foo9134
    | Bar

[<RequireQualifiedAccess>]
module Foo9135 =
    let foo: Foo9135 = Foo9135.Foo Foo9134.foo

    let tryGetFoo (foo: Foo9135) : Foo9134 option =
        match foo with
        | Foo9135.Foo foo -> Some foo
        | Foo9135.Bar -> None

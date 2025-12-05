namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9136 =
    | Foo of Foo9135
    | Bar

[<RequireQualifiedAccess>]
module Foo9136 =
    let foo: Foo9136 = Foo9136.Foo Foo9135.foo

    let tryGetFoo (foo: Foo9136) : Foo9135 option =
        match foo with
        | Foo9136.Foo foo -> Some foo
        | Foo9136.Bar -> None

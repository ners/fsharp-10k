namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9569 =
    | Foo of Foo9568
    | Bar

[<RequireQualifiedAccess>]
module Foo9569 =
    let foo: Foo9569 = Foo9569.Foo Foo9568.foo

    let tryGetFoo (foo: Foo9569) : Foo9568 option =
        match foo with
        | Foo9569.Foo foo -> Some foo
        | Foo9569.Bar -> None

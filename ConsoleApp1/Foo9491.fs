namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9491 =
    | Foo of Foo9490
    | Bar

[<RequireQualifiedAccess>]
module Foo9491 =
    let foo: Foo9491 = Foo9491.Foo Foo9490.foo

    let tryGetFoo (foo: Foo9491) : Foo9490 option =
        match foo with
        | Foo9491.Foo foo -> Some foo
        | Foo9491.Bar -> None

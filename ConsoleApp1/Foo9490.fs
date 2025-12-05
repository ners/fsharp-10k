namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9490 =
    | Foo of Foo9489
    | Bar

[<RequireQualifiedAccess>]
module Foo9490 =
    let foo: Foo9490 = Foo9490.Foo Foo9489.foo

    let tryGetFoo (foo: Foo9490) : Foo9489 option =
        match foo with
        | Foo9490.Foo foo -> Some foo
        | Foo9490.Bar -> None

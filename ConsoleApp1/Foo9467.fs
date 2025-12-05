namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9467 =
    | Foo of Foo9466
    | Bar

[<RequireQualifiedAccess>]
module Foo9467 =
    let foo: Foo9467 = Foo9467.Foo Foo9466.foo

    let tryGetFoo (foo: Foo9467) : Foo9466 option =
        match foo with
        | Foo9467.Foo foo -> Some foo
        | Foo9467.Bar -> None

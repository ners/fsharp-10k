namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9582 =
    | Foo of Foo9581
    | Bar

[<RequireQualifiedAccess>]
module Foo9582 =
    let foo: Foo9582 = Foo9582.Foo Foo9581.foo

    let tryGetFoo (foo: Foo9582) : Foo9581 option =
        match foo with
        | Foo9582.Foo foo -> Some foo
        | Foo9582.Bar -> None

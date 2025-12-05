namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9966 =
    | Foo of Foo9965
    | Bar

[<RequireQualifiedAccess>]
module Foo9966 =
    let foo: Foo9966 = Foo9966.Foo Foo9965.foo

    let tryGetFoo (foo: Foo9966) : Foo9965 option =
        match foo with
        | Foo9966.Foo foo -> Some foo
        | Foo9966.Bar -> None

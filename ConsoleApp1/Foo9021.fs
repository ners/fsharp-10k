namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9021 =
    | Foo of Foo9020
    | Bar

[<RequireQualifiedAccess>]
module Foo9021 =
    let foo: Foo9021 = Foo9021.Foo Foo9020.foo

    let tryGetFoo (foo: Foo9021) : Foo9020 option =
        match foo with
        | Foo9021.Foo foo -> Some foo
        | Foo9021.Bar -> None

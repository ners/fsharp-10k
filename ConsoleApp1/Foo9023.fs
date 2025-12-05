namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9023 =
    | Foo of Foo9022
    | Bar

[<RequireQualifiedAccess>]
module Foo9023 =
    let foo: Foo9023 = Foo9023.Foo Foo9022.foo

    let tryGetFoo (foo: Foo9023) : Foo9022 option =
        match foo with
        | Foo9023.Foo foo -> Some foo
        | Foo9023.Bar -> None

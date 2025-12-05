namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9024 =
    | Foo of Foo9023
    | Bar

[<RequireQualifiedAccess>]
module Foo9024 =
    let foo: Foo9024 = Foo9024.Foo Foo9023.foo

    let tryGetFoo (foo: Foo9024) : Foo9023 option =
        match foo with
        | Foo9024.Foo foo -> Some foo
        | Foo9024.Bar -> None

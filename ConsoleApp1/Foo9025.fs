namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9025 =
    | Foo of Foo9024
    | Bar

[<RequireQualifiedAccess>]
module Foo9025 =
    let foo: Foo9025 = Foo9025.Foo Foo9024.foo

    let tryGetFoo (foo: Foo9025) : Foo9024 option =
        match foo with
        | Foo9025.Foo foo -> Some foo
        | Foo9025.Bar -> None

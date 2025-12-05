namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9026 =
    | Foo of Foo9025
    | Bar

[<RequireQualifiedAccess>]
module Foo9026 =
    let foo: Foo9026 = Foo9026.Foo Foo9025.foo

    let tryGetFoo (foo: Foo9026) : Foo9025 option =
        match foo with
        | Foo9026.Foo foo -> Some foo
        | Foo9026.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9405 =
    | Foo of Foo9404
    | Bar

[<RequireQualifiedAccess>]
module Foo9405 =
    let foo: Foo9405 = Foo9405.Foo Foo9404.foo

    let tryGetFoo (foo: Foo9405) : Foo9404 option =
        match foo with
        | Foo9405.Foo foo -> Some foo
        | Foo9405.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9049 =
    | Foo of Foo9048
    | Bar

[<RequireQualifiedAccess>]
module Foo9049 =
    let foo: Foo9049 = Foo9049.Foo Foo9048.foo

    let tryGetFoo (foo: Foo9049) : Foo9048 option =
        match foo with
        | Foo9049.Foo foo -> Some foo
        | Foo9049.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3973 =
    | Foo of Foo3972
    | Bar

[<RequireQualifiedAccess>]
module Foo3973 =
    let foo: Foo3973 = Foo3973.Foo Foo3972.foo

    let tryGetFoo (foo: Foo3973) : Foo3972 option =
        match foo with
        | Foo3973.Foo foo -> Some foo
        | Foo3973.Bar -> None

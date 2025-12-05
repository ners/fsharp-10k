namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9973 =
    | Foo of Foo9972
    | Bar

[<RequireQualifiedAccess>]
module Foo9973 =
    let foo: Foo9973 = Foo9973.Foo Foo9972.foo

    let tryGetFoo (foo: Foo9973) : Foo9972 option =
        match foo with
        | Foo9973.Foo foo -> Some foo
        | Foo9973.Bar -> None

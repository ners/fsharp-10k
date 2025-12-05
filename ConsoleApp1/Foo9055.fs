namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9055 =
    | Foo of Foo9054
    | Bar

[<RequireQualifiedAccess>]
module Foo9055 =
    let foo: Foo9055 = Foo9055.Foo Foo9054.foo

    let tryGetFoo (foo: Foo9055) : Foo9054 option =
        match foo with
        | Foo9055.Foo foo -> Some foo
        | Foo9055.Bar -> None

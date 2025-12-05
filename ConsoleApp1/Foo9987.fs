namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9987 =
    | Foo of Foo9986
    | Bar

[<RequireQualifiedAccess>]
module Foo9987 =
    let foo: Foo9987 = Foo9987.Foo Foo9986.foo

    let tryGetFoo (foo: Foo9987) : Foo9986 option =
        match foo with
        | Foo9987.Foo foo -> Some foo
        | Foo9987.Bar -> None

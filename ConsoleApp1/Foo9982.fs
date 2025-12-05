namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9982 =
    | Foo of Foo9981
    | Bar

[<RequireQualifiedAccess>]
module Foo9982 =
    let foo: Foo9982 = Foo9982.Foo Foo9981.foo

    let tryGetFoo (foo: Foo9982) : Foo9981 option =
        match foo with
        | Foo9982.Foo foo -> Some foo
        | Foo9982.Bar -> None

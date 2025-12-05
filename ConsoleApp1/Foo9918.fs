namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9918 =
    | Foo of Foo9917
    | Bar

[<RequireQualifiedAccess>]
module Foo9918 =
    let foo: Foo9918 = Foo9918.Foo Foo9917.foo

    let tryGetFoo (foo: Foo9918) : Foo9917 option =
        match foo with
        | Foo9918.Foo foo -> Some foo
        | Foo9918.Bar -> None

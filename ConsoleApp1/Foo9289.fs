namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9289 =
    | Foo of Foo9288
    | Bar

[<RequireQualifiedAccess>]
module Foo9289 =
    let foo: Foo9289 = Foo9289.Foo Foo9288.foo

    let tryGetFoo (foo: Foo9289) : Foo9288 option =
        match foo with
        | Foo9289.Foo foo -> Some foo
        | Foo9289.Bar -> None

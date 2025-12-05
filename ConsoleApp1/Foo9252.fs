namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9252 =
    | Foo of Foo9251
    | Bar

[<RequireQualifiedAccess>]
module Foo9252 =
    let foo: Foo9252 = Foo9252.Foo Foo9251.foo

    let tryGetFoo (foo: Foo9252) : Foo9251 option =
        match foo with
        | Foo9252.Foo foo -> Some foo
        | Foo9252.Bar -> None

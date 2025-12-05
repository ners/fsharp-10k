namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9251 =
    | Foo of Foo9250
    | Bar

[<RequireQualifiedAccess>]
module Foo9251 =
    let foo: Foo9251 = Foo9251.Foo Foo9250.foo

    let tryGetFoo (foo: Foo9251) : Foo9250 option =
        match foo with
        | Foo9251.Foo foo -> Some foo
        | Foo9251.Bar -> None

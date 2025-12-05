namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9132 =
    | Foo of Foo9131
    | Bar

[<RequireQualifiedAccess>]
module Foo9132 =
    let foo: Foo9132 = Foo9132.Foo Foo9131.foo

    let tryGetFoo (foo: Foo9132) : Foo9131 option =
        match foo with
        | Foo9132.Foo foo -> Some foo
        | Foo9132.Bar -> None

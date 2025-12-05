namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9369 =
    | Foo of Foo9368
    | Bar

[<RequireQualifiedAccess>]
module Foo9369 =
    let foo: Foo9369 = Foo9369.Foo Foo9368.foo

    let tryGetFoo (foo: Foo9369) : Foo9368 option =
        match foo with
        | Foo9369.Foo foo -> Some foo
        | Foo9369.Bar -> None

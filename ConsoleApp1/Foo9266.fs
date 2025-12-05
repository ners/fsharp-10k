namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9266 =
    | Foo of Foo9265
    | Bar

[<RequireQualifiedAccess>]
module Foo9266 =
    let foo: Foo9266 = Foo9266.Foo Foo9265.foo

    let tryGetFoo (foo: Foo9266) : Foo9265 option =
        match foo with
        | Foo9266.Foo foo -> Some foo
        | Foo9266.Bar -> None

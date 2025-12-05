namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9219 =
    | Foo of Foo9218
    | Bar

[<RequireQualifiedAccess>]
module Foo9219 =
    let foo: Foo9219 = Foo9219.Foo Foo9218.foo

    let tryGetFoo (foo: Foo9219) : Foo9218 option =
        match foo with
        | Foo9219.Foo foo -> Some foo
        | Foo9219.Bar -> None

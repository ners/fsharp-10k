namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9241 =
    | Foo of Foo9240
    | Bar

[<RequireQualifiedAccess>]
module Foo9241 =
    let foo: Foo9241 = Foo9241.Foo Foo9240.foo

    let tryGetFoo (foo: Foo9241) : Foo9240 option =
        match foo with
        | Foo9241.Foo foo -> Some foo
        | Foo9241.Bar -> None

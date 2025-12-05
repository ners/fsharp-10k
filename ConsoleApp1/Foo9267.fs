namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9267 =
    | Foo of Foo9266
    | Bar

[<RequireQualifiedAccess>]
module Foo9267 =
    let foo: Foo9267 = Foo9267.Foo Foo9266.foo

    let tryGetFoo (foo: Foo9267) : Foo9266 option =
        match foo with
        | Foo9267.Foo foo -> Some foo
        | Foo9267.Bar -> None

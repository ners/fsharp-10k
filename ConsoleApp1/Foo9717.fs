namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9717 =
    | Foo of Foo9716
    | Bar

[<RequireQualifiedAccess>]
module Foo9717 =
    let foo: Foo9717 = Foo9717.Foo Foo9716.foo

    let tryGetFoo (foo: Foo9717) : Foo9716 option =
        match foo with
        | Foo9717.Foo foo -> Some foo
        | Foo9717.Bar -> None

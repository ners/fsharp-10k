namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9675 =
    | Foo of Foo9674
    | Bar

[<RequireQualifiedAccess>]
module Foo9675 =
    let foo: Foo9675 = Foo9675.Foo Foo9674.foo

    let tryGetFoo (foo: Foo9675) : Foo9674 option =
        match foo with
        | Foo9675.Foo foo -> Some foo
        | Foo9675.Bar -> None

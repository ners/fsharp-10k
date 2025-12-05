namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9718 =
    | Foo of Foo9717
    | Bar

[<RequireQualifiedAccess>]
module Foo9718 =
    let foo: Foo9718 = Foo9718.Foo Foo9717.foo

    let tryGetFoo (foo: Foo9718) : Foo9717 option =
        match foo with
        | Foo9718.Foo foo -> Some foo
        | Foo9718.Bar -> None

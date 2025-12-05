namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9451 =
    | Foo of Foo9450
    | Bar

[<RequireQualifiedAccess>]
module Foo9451 =
    let foo: Foo9451 = Foo9451.Foo Foo9450.foo

    let tryGetFoo (foo: Foo9451) : Foo9450 option =
        match foo with
        | Foo9451.Foo foo -> Some foo
        | Foo9451.Bar -> None

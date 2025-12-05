namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9642 =
    | Foo of Foo9641
    | Bar

[<RequireQualifiedAccess>]
module Foo9642 =
    let foo: Foo9642 = Foo9642.Foo Foo9641.foo

    let tryGetFoo (foo: Foo9642) : Foo9641 option =
        match foo with
        | Foo9642.Foo foo -> Some foo
        | Foo9642.Bar -> None

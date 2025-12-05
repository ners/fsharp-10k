namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9679 =
    | Foo of Foo9678
    | Bar

[<RequireQualifiedAccess>]
module Foo9679 =
    let foo: Foo9679 = Foo9679.Foo Foo9678.foo

    let tryGetFoo (foo: Foo9679) : Foo9678 option =
        match foo with
        | Foo9679.Foo foo -> Some foo
        | Foo9679.Bar -> None

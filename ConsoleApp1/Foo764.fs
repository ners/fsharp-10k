namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo764 =
    | Foo of Foo763
    | Bar

[<RequireQualifiedAccess>]
module Foo764 =
    let foo: Foo764 = Foo764.Foo Foo763.foo

    let tryGetFoo (foo: Foo764) : Foo763 option =
        match foo with
        | Foo764.Foo foo -> Some foo
        | Foo764.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo415 =
    | Foo of Foo414
    | Bar

[<RequireQualifiedAccess>]
module Foo415 =
    let foo: Foo415 = Foo415.Foo Foo414.foo

    let tryGetFoo (foo: Foo415) : Foo414 option =
        match foo with
        | Foo415.Foo foo -> Some foo
        | Foo415.Bar -> None

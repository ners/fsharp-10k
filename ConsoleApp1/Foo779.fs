namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo779 =
    | Foo of Foo778
    | Bar

[<RequireQualifiedAccess>]
module Foo779 =
    let foo: Foo779 = Foo779.Foo Foo778.foo

    let tryGetFoo (foo: Foo779) : Foo778 option =
        match foo with
        | Foo779.Foo foo -> Some foo
        | Foo779.Bar -> None

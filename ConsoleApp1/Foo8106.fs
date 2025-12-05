namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8106 =
    | Foo of Foo8105
    | Bar

[<RequireQualifiedAccess>]
module Foo8106 =
    let foo: Foo8106 = Foo8106.Foo Foo8105.foo

    let tryGetFoo (foo: Foo8106) : Foo8105 option =
        match foo with
        | Foo8106.Foo foo -> Some foo
        | Foo8106.Bar -> None

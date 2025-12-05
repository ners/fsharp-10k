namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo281 =
    | Foo of Foo280
    | Bar

[<RequireQualifiedAccess>]
module Foo281 =
    let foo: Foo281 = Foo281.Foo Foo280.foo

    let tryGetFoo (foo: Foo281) : Foo280 option =
        match foo with
        | Foo281.Foo foo -> Some foo
        | Foo281.Bar -> None

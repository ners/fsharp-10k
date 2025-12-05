namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo414 =
    | Foo of Foo413
    | Bar

[<RequireQualifiedAccess>]
module Foo414 =
    let foo: Foo414 = Foo414.Foo Foo413.foo

    let tryGetFoo (foo: Foo414) : Foo413 option =
        match foo with
        | Foo414.Foo foo -> Some foo
        | Foo414.Bar -> None

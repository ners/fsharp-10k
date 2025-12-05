namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4414 =
    | Foo of Foo4413
    | Bar

[<RequireQualifiedAccess>]
module Foo4414 =
    let foo: Foo4414 = Foo4414.Foo Foo4413.foo

    let tryGetFoo (foo: Foo4414) : Foo4413 option =
        match foo with
        | Foo4414.Foo foo -> Some foo
        | Foo4414.Bar -> None

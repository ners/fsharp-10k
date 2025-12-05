namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo133 =
    | Foo of Foo132
    | Bar

[<RequireQualifiedAccess>]
module Foo133 =
    let foo: Foo133 = Foo133.Foo Foo132.foo

    let tryGetFoo (foo: Foo133) : Foo132 option =
        match foo with
        | Foo133.Foo foo -> Some foo
        | Foo133.Bar -> None

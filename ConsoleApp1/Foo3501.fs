namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3501 =
    | Foo of Foo3500
    | Bar

[<RequireQualifiedAccess>]
module Foo3501 =
    let foo: Foo3501 = Foo3501.Foo Foo3500.foo

    let tryGetFoo (foo: Foo3501) : Foo3500 option =
        match foo with
        | Foo3501.Foo foo -> Some foo
        | Foo3501.Bar -> None

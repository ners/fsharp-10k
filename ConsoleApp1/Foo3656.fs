namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3656 =
    | Foo of Foo3655
    | Bar

[<RequireQualifiedAccess>]
module Foo3656 =
    let foo: Foo3656 = Foo3656.Foo Foo3655.foo

    let tryGetFoo (foo: Foo3656) : Foo3655 option =
        match foo with
        | Foo3656.Foo foo -> Some foo
        | Foo3656.Bar -> None

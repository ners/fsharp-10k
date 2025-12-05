namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3719 =
    | Foo of Foo3718
    | Bar

[<RequireQualifiedAccess>]
module Foo3719 =
    let foo: Foo3719 = Foo3719.Foo Foo3718.foo

    let tryGetFoo (foo: Foo3719) : Foo3718 option =
        match foo with
        | Foo3719.Foo foo -> Some foo
        | Foo3719.Bar -> None

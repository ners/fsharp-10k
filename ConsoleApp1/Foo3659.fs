namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3659 =
    | Foo of Foo3658
    | Bar

[<RequireQualifiedAccess>]
module Foo3659 =
    let foo: Foo3659 = Foo3659.Foo Foo3658.foo

    let tryGetFoo (foo: Foo3659) : Foo3658 option =
        match foo with
        | Foo3659.Foo foo -> Some foo
        | Foo3659.Bar -> None

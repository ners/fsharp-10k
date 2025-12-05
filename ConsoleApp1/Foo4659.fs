namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4659 =
    | Foo of Foo4658
    | Bar

[<RequireQualifiedAccess>]
module Foo4659 =
    let foo: Foo4659 = Foo4659.Foo Foo4658.foo

    let tryGetFoo (foo: Foo4659) : Foo4658 option =
        match foo with
        | Foo4659.Foo foo -> Some foo
        | Foo4659.Bar -> None

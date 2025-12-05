namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4609 =
    | Foo of Foo4608
    | Bar

[<RequireQualifiedAccess>]
module Foo4609 =
    let foo: Foo4609 = Foo4609.Foo Foo4608.foo

    let tryGetFoo (foo: Foo4609) : Foo4608 option =
        match foo with
        | Foo4609.Foo foo -> Some foo
        | Foo4609.Bar -> None

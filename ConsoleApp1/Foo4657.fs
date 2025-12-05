namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4657 =
    | Foo of Foo4656
    | Bar

[<RequireQualifiedAccess>]
module Foo4657 =
    let foo: Foo4657 = Foo4657.Foo Foo4656.foo

    let tryGetFoo (foo: Foo4657) : Foo4656 option =
        match foo with
        | Foo4657.Foo foo -> Some foo
        | Foo4657.Bar -> None

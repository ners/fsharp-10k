namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo106 =
    | Foo of Foo105
    | Bar

[<RequireQualifiedAccess>]
module Foo106 =
    let foo: Foo106 = Foo106.Foo Foo105.foo

    let tryGetFoo (foo: Foo106) : Foo105 option =
        match foo with
        | Foo106.Foo foo -> Some foo
        | Foo106.Bar -> None

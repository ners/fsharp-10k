namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3569 =
    | Foo of Foo3568
    | Bar

[<RequireQualifiedAccess>]
module Foo3569 =
    let foo: Foo3569 = Foo3569.Foo Foo3568.foo

    let tryGetFoo (foo: Foo3569) : Foo3568 option =
        match foo with
        | Foo3569.Foo foo -> Some foo
        | Foo3569.Bar -> None

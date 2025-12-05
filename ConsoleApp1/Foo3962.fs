namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3962 =
    | Foo of Foo3961
    | Bar

[<RequireQualifiedAccess>]
module Foo3962 =
    let foo: Foo3962 = Foo3962.Foo Foo3961.foo

    let tryGetFoo (foo: Foo3962) : Foo3961 option =
        match foo with
        | Foo3962.Foo foo -> Some foo
        | Foo3962.Bar -> None

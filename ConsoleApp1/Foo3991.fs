namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3991 =
    | Foo of Foo3990
    | Bar

[<RequireQualifiedAccess>]
module Foo3991 =
    let foo: Foo3991 = Foo3991.Foo Foo3990.foo

    let tryGetFoo (foo: Foo3991) : Foo3990 option =
        match foo with
        | Foo3991.Foo foo -> Some foo
        | Foo3991.Bar -> None

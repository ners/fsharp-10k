namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3992 =
    | Foo of Foo3991
    | Bar

[<RequireQualifiedAccess>]
module Foo3992 =
    let foo: Foo3992 = Foo3992.Foo Foo3991.foo

    let tryGetFoo (foo: Foo3992) : Foo3991 option =
        match foo with
        | Foo3992.Foo foo -> Some foo
        | Foo3992.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3680 =
    | Foo of Foo3679
    | Bar

[<RequireQualifiedAccess>]
module Foo3680 =
    let foo: Foo3680 = Foo3680.Foo Foo3679.foo

    let tryGetFoo (foo: Foo3680) : Foo3679 option =
        match foo with
        | Foo3680.Foo foo -> Some foo
        | Foo3680.Bar -> None

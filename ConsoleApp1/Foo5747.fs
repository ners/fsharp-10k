namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5747 =
    | Foo of Foo5746
    | Bar

[<RequireQualifiedAccess>]
module Foo5747 =
    let foo: Foo5747 = Foo5747.Foo Foo5746.foo

    let tryGetFoo (foo: Foo5747) : Foo5746 option =
        match foo with
        | Foo5747.Foo foo -> Some foo
        | Foo5747.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4747 =
    | Foo of Foo4746
    | Bar

[<RequireQualifiedAccess>]
module Foo4747 =
    let foo: Foo4747 = Foo4747.Foo Foo4746.foo

    let tryGetFoo (foo: Foo4747) : Foo4746 option =
        match foo with
        | Foo4747.Foo foo -> Some foo
        | Foo4747.Bar -> None

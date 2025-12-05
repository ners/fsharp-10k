namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4766 =
    | Foo of Foo4765
    | Bar

[<RequireQualifiedAccess>]
module Foo4766 =
    let foo: Foo4766 = Foo4766.Foo Foo4765.foo

    let tryGetFoo (foo: Foo4766) : Foo4765 option =
        match foo with
        | Foo4766.Foo foo -> Some foo
        | Foo4766.Bar -> None

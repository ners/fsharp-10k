namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4498 =
    | Foo of Foo4497
    | Bar

[<RequireQualifiedAccess>]
module Foo4498 =
    let foo: Foo4498 = Foo4498.Foo Foo4497.foo

    let tryGetFoo (foo: Foo4498) : Foo4497 option =
        match foo with
        | Foo4498.Foo foo -> Some foo
        | Foo4498.Bar -> None

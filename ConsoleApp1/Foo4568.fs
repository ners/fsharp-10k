namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4568 =
    | Foo of Foo4567
    | Bar

[<RequireQualifiedAccess>]
module Foo4568 =
    let foo: Foo4568 = Foo4568.Foo Foo4567.foo

    let tryGetFoo (foo: Foo4568) : Foo4567 option =
        match foo with
        | Foo4568.Foo foo -> Some foo
        | Foo4568.Bar -> None

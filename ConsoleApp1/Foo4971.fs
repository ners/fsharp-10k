namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4971 =
    | Foo of Foo4970
    | Bar

[<RequireQualifiedAccess>]
module Foo4971 =
    let foo: Foo4971 = Foo4971.Foo Foo4970.foo

    let tryGetFoo (foo: Foo4971) : Foo4970 option =
        match foo with
        | Foo4971.Foo foo -> Some foo
        | Foo4971.Bar -> None

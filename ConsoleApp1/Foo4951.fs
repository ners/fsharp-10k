namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4951 =
    | Foo of Foo4950
    | Bar

[<RequireQualifiedAccess>]
module Foo4951 =
    let foo: Foo4951 = Foo4951.Foo Foo4950.foo

    let tryGetFoo (foo: Foo4951) : Foo4950 option =
        match foo with
        | Foo4951.Foo foo -> Some foo
        | Foo4951.Bar -> None

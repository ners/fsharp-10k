namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4572 =
    | Foo of Foo4571
    | Bar

[<RequireQualifiedAccess>]
module Foo4572 =
    let foo: Foo4572 = Foo4572.Foo Foo4571.foo

    let tryGetFoo (foo: Foo4572) : Foo4571 option =
        match foo with
        | Foo4572.Foo foo -> Some foo
        | Foo4572.Bar -> None

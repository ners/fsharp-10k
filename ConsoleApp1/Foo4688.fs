namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4688 =
    | Foo of Foo4687
    | Bar

[<RequireQualifiedAccess>]
module Foo4688 =
    let foo: Foo4688 = Foo4688.Foo Foo4687.foo

    let tryGetFoo (foo: Foo4688) : Foo4687 option =
        match foo with
        | Foo4688.Foo foo -> Some foo
        | Foo4688.Bar -> None

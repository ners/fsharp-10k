namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4756 =
    | Foo of Foo4755
    | Bar

[<RequireQualifiedAccess>]
module Foo4756 =
    let foo: Foo4756 = Foo4756.Foo Foo4755.foo

    let tryGetFoo (foo: Foo4756) : Foo4755 option =
        match foo with
        | Foo4756.Foo foo -> Some foo
        | Foo4756.Bar -> None

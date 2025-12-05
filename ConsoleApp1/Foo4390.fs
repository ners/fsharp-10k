namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4390 =
    | Foo of Foo4389
    | Bar

[<RequireQualifiedAccess>]
module Foo4390 =
    let foo: Foo4390 = Foo4390.Foo Foo4389.foo

    let tryGetFoo (foo: Foo4390) : Foo4389 option =
        match foo with
        | Foo4390.Foo foo -> Some foo
        | Foo4390.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4758 =
    | Foo of Foo4757
    | Bar

[<RequireQualifiedAccess>]
module Foo4758 =
    let foo: Foo4758 = Foo4758.Foo Foo4757.foo

    let tryGetFoo (foo: Foo4758) : Foo4757 option =
        match foo with
        | Foo4758.Foo foo -> Some foo
        | Foo4758.Bar -> None

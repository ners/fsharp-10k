namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4765 =
    | Foo of Foo4764
    | Bar

[<RequireQualifiedAccess>]
module Foo4765 =
    let foo: Foo4765 = Foo4765.Foo Foo4764.foo

    let tryGetFoo (foo: Foo4765) : Foo4764 option =
        match foo with
        | Foo4765.Foo foo -> Some foo
        | Foo4765.Bar -> None

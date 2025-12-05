namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4608 =
    | Foo of Foo4607
    | Bar

[<RequireQualifiedAccess>]
module Foo4608 =
    let foo: Foo4608 = Foo4608.Foo Foo4607.foo

    let tryGetFoo (foo: Foo4608) : Foo4607 option =
        match foo with
        | Foo4608.Foo foo -> Some foo
        | Foo4608.Bar -> None

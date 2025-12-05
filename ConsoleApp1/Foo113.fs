namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo113 =
    | Foo of Foo112
    | Bar

[<RequireQualifiedAccess>]
module Foo113 =
    let foo: Foo113 = Foo113.Foo Foo112.foo

    let tryGetFoo (foo: Foo113) : Foo112 option =
        match foo with
        | Foo113.Foo foo -> Some foo
        | Foo113.Bar -> None

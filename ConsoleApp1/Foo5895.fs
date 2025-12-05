namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5895 =
    | Foo of Foo5894
    | Bar

[<RequireQualifiedAccess>]
module Foo5895 =
    let foo: Foo5895 = Foo5895.Foo Foo5894.foo

    let tryGetFoo (foo: Foo5895) : Foo5894 option =
        match foo with
        | Foo5895.Foo foo -> Some foo
        | Foo5895.Bar -> None

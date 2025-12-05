namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5432 =
    | Foo of Foo5431
    | Bar

[<RequireQualifiedAccess>]
module Foo5432 =
    let foo: Foo5432 = Foo5432.Foo Foo5431.foo

    let tryGetFoo (foo: Foo5432) : Foo5431 option =
        match foo with
        | Foo5432.Foo foo -> Some foo
        | Foo5432.Bar -> None

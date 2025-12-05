namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5340 =
    | Foo of Foo5339
    | Bar

[<RequireQualifiedAccess>]
module Foo5340 =
    let foo: Foo5340 = Foo5340.Foo Foo5339.foo

    let tryGetFoo (foo: Foo5340) : Foo5339 option =
        match foo with
        | Foo5340.Foo foo -> Some foo
        | Foo5340.Bar -> None

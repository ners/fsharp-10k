namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5339 =
    | Foo of Foo5338
    | Bar

[<RequireQualifiedAccess>]
module Foo5339 =
    let foo: Foo5339 = Foo5339.Foo Foo5338.foo

    let tryGetFoo (foo: Foo5339) : Foo5338 option =
        match foo with
        | Foo5339.Foo foo -> Some foo
        | Foo5339.Bar -> None

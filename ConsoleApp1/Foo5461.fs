namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5461 =
    | Foo of Foo5460
    | Bar

[<RequireQualifiedAccess>]
module Foo5461 =
    let foo: Foo5461 = Foo5461.Foo Foo5460.foo

    let tryGetFoo (foo: Foo5461) : Foo5460 option =
        match foo with
        | Foo5461.Foo foo -> Some foo
        | Foo5461.Bar -> None

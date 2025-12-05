namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5478 =
    | Foo of Foo5477
    | Bar

[<RequireQualifiedAccess>]
module Foo5478 =
    let foo: Foo5478 = Foo5478.Foo Foo5477.foo

    let tryGetFoo (foo: Foo5478) : Foo5477 option =
        match foo with
        | Foo5478.Foo foo -> Some foo
        | Foo5478.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5429 =
    | Foo of Foo5428
    | Bar

[<RequireQualifiedAccess>]
module Foo5429 =
    let foo: Foo5429 = Foo5429.Foo Foo5428.foo

    let tryGetFoo (foo: Foo5429) : Foo5428 option =
        match foo with
        | Foo5429.Foo foo -> Some foo
        | Foo5429.Bar -> None

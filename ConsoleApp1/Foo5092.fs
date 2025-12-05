namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5092 =
    | Foo of Foo5091
    | Bar

[<RequireQualifiedAccess>]
module Foo5092 =
    let foo: Foo5092 = Foo5092.Foo Foo5091.foo

    let tryGetFoo (foo: Foo5092) : Foo5091 option =
        match foo with
        | Foo5092.Foo foo -> Some foo
        | Foo5092.Bar -> None

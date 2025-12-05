namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5093 =
    | Foo of Foo5092
    | Bar

[<RequireQualifiedAccess>]
module Foo5093 =
    let foo: Foo5093 = Foo5093.Foo Foo5092.foo

    let tryGetFoo (foo: Foo5093) : Foo5092 option =
        match foo with
        | Foo5093.Foo foo -> Some foo
        | Foo5093.Bar -> None

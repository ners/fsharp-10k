namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5434 =
    | Foo of Foo5433
    | Bar

[<RequireQualifiedAccess>]
module Foo5434 =
    let foo: Foo5434 = Foo5434.Foo Foo5433.foo

    let tryGetFoo (foo: Foo5434) : Foo5433 option =
        match foo with
        | Foo5434.Foo foo -> Some foo
        | Foo5434.Bar -> None

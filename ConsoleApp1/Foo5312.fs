namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5312 =
    | Foo of Foo5311
    | Bar

[<RequireQualifiedAccess>]
module Foo5312 =
    let foo: Foo5312 = Foo5312.Foo Foo5311.foo

    let tryGetFoo (foo: Foo5312) : Foo5311 option =
        match foo with
        | Foo5312.Foo foo -> Some foo
        | Foo5312.Bar -> None

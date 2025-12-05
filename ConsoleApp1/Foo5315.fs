namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5315 =
    | Foo of Foo5314
    | Bar

[<RequireQualifiedAccess>]
module Foo5315 =
    let foo: Foo5315 = Foo5315.Foo Foo5314.foo

    let tryGetFoo (foo: Foo5315) : Foo5314 option =
        match foo with
        | Foo5315.Foo foo -> Some foo
        | Foo5315.Bar -> None

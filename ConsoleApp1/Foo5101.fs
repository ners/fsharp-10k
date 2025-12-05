namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5101 =
    | Foo of Foo5100
    | Bar

[<RequireQualifiedAccess>]
module Foo5101 =
    let foo: Foo5101 = Foo5101.Foo Foo5100.foo

    let tryGetFoo (foo: Foo5101) : Foo5100 option =
        match foo with
        | Foo5101.Foo foo -> Some foo
        | Foo5101.Bar -> None

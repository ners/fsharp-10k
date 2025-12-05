namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5987 =
    | Foo of Foo5986
    | Bar

[<RequireQualifiedAccess>]
module Foo5987 =
    let foo: Foo5987 = Foo5987.Foo Foo5986.foo

    let tryGetFoo (foo: Foo5987) : Foo5986 option =
        match foo with
        | Foo5987.Foo foo -> Some foo
        | Foo5987.Bar -> None

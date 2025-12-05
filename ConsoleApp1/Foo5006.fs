namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5006 =
    | Foo of Foo5005
    | Bar

[<RequireQualifiedAccess>]
module Foo5006 =
    let foo: Foo5006 = Foo5006.Foo Foo5005.foo

    let tryGetFoo (foo: Foo5006) : Foo5005 option =
        match foo with
        | Foo5006.Foo foo -> Some foo
        | Foo5006.Bar -> None

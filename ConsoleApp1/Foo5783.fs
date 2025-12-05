namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5783 =
    | Foo of Foo5782
    | Bar

[<RequireQualifiedAccess>]
module Foo5783 =
    let foo: Foo5783 = Foo5783.Foo Foo5782.foo

    let tryGetFoo (foo: Foo5783) : Foo5782 option =
        match foo with
        | Foo5783.Foo foo -> Some foo
        | Foo5783.Bar -> None

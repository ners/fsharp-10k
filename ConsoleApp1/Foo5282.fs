namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5282 =
    | Foo of Foo5281
    | Bar

[<RequireQualifiedAccess>]
module Foo5282 =
    let foo: Foo5282 = Foo5282.Foo Foo5281.foo

    let tryGetFoo (foo: Foo5282) : Foo5281 option =
        match foo with
        | Foo5282.Foo foo -> Some foo
        | Foo5282.Bar -> None

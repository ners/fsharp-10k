namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5268 =
    | Foo of Foo5267
    | Bar

[<RequireQualifiedAccess>]
module Foo5268 =
    let foo: Foo5268 = Foo5268.Foo Foo5267.foo

    let tryGetFoo (foo: Foo5268) : Foo5267 option =
        match foo with
        | Foo5268.Foo foo -> Some foo
        | Foo5268.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5404 =
    | Foo of Foo5403
    | Bar

[<RequireQualifiedAccess>]
module Foo5404 =
    let foo: Foo5404 = Foo5404.Foo Foo5403.foo

    let tryGetFoo (foo: Foo5404) : Foo5403 option =
        match foo with
        | Foo5404.Foo foo -> Some foo
        | Foo5404.Bar -> None

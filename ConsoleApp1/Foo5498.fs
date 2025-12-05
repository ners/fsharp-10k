namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5498 =
    | Foo of Foo5497
    | Bar

[<RequireQualifiedAccess>]
module Foo5498 =
    let foo: Foo5498 = Foo5498.Foo Foo5497.foo

    let tryGetFoo (foo: Foo5498) : Foo5497 option =
        match foo with
        | Foo5498.Foo foo -> Some foo
        | Foo5498.Bar -> None

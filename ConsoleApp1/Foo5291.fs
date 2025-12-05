namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5291 =
    | Foo of Foo5290
    | Bar

[<RequireQualifiedAccess>]
module Foo5291 =
    let foo: Foo5291 = Foo5291.Foo Foo5290.foo

    let tryGetFoo (foo: Foo5291) : Foo5290 option =
        match foo with
        | Foo5291.Foo foo -> Some foo
        | Foo5291.Bar -> None

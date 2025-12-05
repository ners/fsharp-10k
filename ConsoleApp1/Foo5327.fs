namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5327 =
    | Foo of Foo5326
    | Bar

[<RequireQualifiedAccess>]
module Foo5327 =
    let foo: Foo5327 = Foo5327.Foo Foo5326.foo

    let tryGetFoo (foo: Foo5327) : Foo5326 option =
        match foo with
        | Foo5327.Foo foo -> Some foo
        | Foo5327.Bar -> None

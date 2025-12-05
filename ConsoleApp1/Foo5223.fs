namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5223 =
    | Foo of Foo5222
    | Bar

[<RequireQualifiedAccess>]
module Foo5223 =
    let foo: Foo5223 = Foo5223.Foo Foo5222.foo

    let tryGetFoo (foo: Foo5223) : Foo5222 option =
        match foo with
        | Foo5223.Foo foo -> Some foo
        | Foo5223.Bar -> None

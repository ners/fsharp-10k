namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5007 =
    | Foo of Foo5006
    | Bar

[<RequireQualifiedAccess>]
module Foo5007 =
    let foo: Foo5007 = Foo5007.Foo Foo5006.foo

    let tryGetFoo (foo: Foo5007) : Foo5006 option =
        match foo with
        | Foo5007.Foo foo -> Some foo
        | Foo5007.Bar -> None

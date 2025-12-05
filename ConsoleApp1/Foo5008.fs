namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5008 =
    | Foo of Foo5007
    | Bar

[<RequireQualifiedAccess>]
module Foo5008 =
    let foo: Foo5008 = Foo5008.Foo Foo5007.foo

    let tryGetFoo (foo: Foo5008) : Foo5007 option =
        match foo with
        | Foo5008.Foo foo -> Some foo
        | Foo5008.Bar -> None

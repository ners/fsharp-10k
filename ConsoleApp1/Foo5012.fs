namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5012 =
    | Foo of Foo5011
    | Bar

[<RequireQualifiedAccess>]
module Foo5012 =
    let foo: Foo5012 = Foo5012.Foo Foo5011.foo

    let tryGetFoo (foo: Foo5012) : Foo5011 option =
        match foo with
        | Foo5012.Foo foo -> Some foo
        | Foo5012.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5061 =
    | Foo of Foo5060
    | Bar

[<RequireQualifiedAccess>]
module Foo5061 =
    let foo: Foo5061 = Foo5061.Foo Foo5060.foo

    let tryGetFoo (foo: Foo5061) : Foo5060 option =
        match foo with
        | Foo5061.Foo foo -> Some foo
        | Foo5061.Bar -> None

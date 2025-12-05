namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5741 =
    | Foo of Foo5740
    | Bar

[<RequireQualifiedAccess>]
module Foo5741 =
    let foo: Foo5741 = Foo5741.Foo Foo5740.foo

    let tryGetFoo (foo: Foo5741) : Foo5740 option =
        match foo with
        | Foo5741.Foo foo -> Some foo
        | Foo5741.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5077 =
    | Foo of Foo5076
    | Bar

[<RequireQualifiedAccess>]
module Foo5077 =
    let foo: Foo5077 = Foo5077.Foo Foo5076.foo

    let tryGetFoo (foo: Foo5077) : Foo5076 option =
        match foo with
        | Foo5077.Foo foo -> Some foo
        | Foo5077.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5798 =
    | Foo of Foo5797
    | Bar

[<RequireQualifiedAccess>]
module Foo5798 =
    let foo: Foo5798 = Foo5798.Foo Foo5797.foo

    let tryGetFoo (foo: Foo5798) : Foo5797 option =
        match foo with
        | Foo5798.Foo foo -> Some foo
        | Foo5798.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5071 =
    | Foo of Foo5070
    | Bar

[<RequireQualifiedAccess>]
module Foo5071 =
    let foo: Foo5071 = Foo5071.Foo Foo5070.foo

    let tryGetFoo (foo: Foo5071) : Foo5070 option =
        match foo with
        | Foo5071.Foo foo -> Some foo
        | Foo5071.Bar -> None

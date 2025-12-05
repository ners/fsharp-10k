namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5687 =
    | Foo of Foo5686
    | Bar

[<RequireQualifiedAccess>]
module Foo5687 =
    let foo: Foo5687 = Foo5687.Foo Foo5686.foo

    let tryGetFoo (foo: Foo5687) : Foo5686 option =
        match foo with
        | Foo5687.Foo foo -> Some foo
        | Foo5687.Bar -> None

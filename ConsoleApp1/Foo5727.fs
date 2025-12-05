namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5727 =
    | Foo of Foo5726
    | Bar

[<RequireQualifiedAccess>]
module Foo5727 =
    let foo: Foo5727 = Foo5727.Foo Foo5726.foo

    let tryGetFoo (foo: Foo5727) : Foo5726 option =
        match foo with
        | Foo5727.Foo foo -> Some foo
        | Foo5727.Bar -> None

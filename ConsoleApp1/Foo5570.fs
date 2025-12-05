namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5570 =
    | Foo of Foo5569
    | Bar

[<RequireQualifiedAccess>]
module Foo5570 =
    let foo: Foo5570 = Foo5570.Foo Foo5569.foo

    let tryGetFoo (foo: Foo5570) : Foo5569 option =
        match foo with
        | Foo5570.Foo foo -> Some foo
        | Foo5570.Bar -> None

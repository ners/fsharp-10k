namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5613 =
    | Foo of Foo5612
    | Bar

[<RequireQualifiedAccess>]
module Foo5613 =
    let foo: Foo5613 = Foo5613.Foo Foo5612.foo

    let tryGetFoo (foo: Foo5613) : Foo5612 option =
        match foo with
        | Foo5613.Foo foo -> Some foo
        | Foo5613.Bar -> None

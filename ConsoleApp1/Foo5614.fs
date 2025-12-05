namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5614 =
    | Foo of Foo5613
    | Bar

[<RequireQualifiedAccess>]
module Foo5614 =
    let foo: Foo5614 = Foo5614.Foo Foo5613.foo

    let tryGetFoo (foo: Foo5614) : Foo5613 option =
        match foo with
        | Foo5614.Foo foo -> Some foo
        | Foo5614.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5615 =
    | Foo of Foo5614
    | Bar

[<RequireQualifiedAccess>]
module Foo5615 =
    let foo: Foo5615 = Foo5615.Foo Foo5614.foo

    let tryGetFoo (foo: Foo5615) : Foo5614 option =
        match foo with
        | Foo5615.Foo foo -> Some foo
        | Foo5615.Bar -> None

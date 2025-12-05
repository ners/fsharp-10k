namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5769 =
    | Foo of Foo5768
    | Bar

[<RequireQualifiedAccess>]
module Foo5769 =
    let foo: Foo5769 = Foo5769.Foo Foo5768.foo

    let tryGetFoo (foo: Foo5769) : Foo5768 option =
        match foo with
        | Foo5769.Foo foo -> Some foo
        | Foo5769.Bar -> None

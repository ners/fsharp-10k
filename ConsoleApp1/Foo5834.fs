namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5834 =
    | Foo of Foo5833
    | Bar

[<RequireQualifiedAccess>]
module Foo5834 =
    let foo: Foo5834 = Foo5834.Foo Foo5833.foo

    let tryGetFoo (foo: Foo5834) : Foo5833 option =
        match foo with
        | Foo5834.Foo foo -> Some foo
        | Foo5834.Bar -> None

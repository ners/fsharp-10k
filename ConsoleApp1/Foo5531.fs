namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5531 =
    | Foo of Foo5530
    | Bar

[<RequireQualifiedAccess>]
module Foo5531 =
    let foo: Foo5531 = Foo5531.Foo Foo5530.foo

    let tryGetFoo (foo: Foo5531) : Foo5530 option =
        match foo with
        | Foo5531.Foo foo -> Some foo
        | Foo5531.Bar -> None

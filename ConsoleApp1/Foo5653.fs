namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5653 =
    | Foo of Foo5652
    | Bar

[<RequireQualifiedAccess>]
module Foo5653 =
    let foo: Foo5653 = Foo5653.Foo Foo5652.foo

    let tryGetFoo (foo: Foo5653) : Foo5652 option =
        match foo with
        | Foo5653.Foo foo -> Some foo
        | Foo5653.Bar -> None

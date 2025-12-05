namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5641 =
    | Foo of Foo5640
    | Bar

[<RequireQualifiedAccess>]
module Foo5641 =
    let foo: Foo5641 = Foo5641.Foo Foo5640.foo

    let tryGetFoo (foo: Foo5641) : Foo5640 option =
        match foo with
        | Foo5641.Foo foo -> Some foo
        | Foo5641.Bar -> None

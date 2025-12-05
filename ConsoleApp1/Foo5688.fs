namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5688 =
    | Foo of Foo5687
    | Bar

[<RequireQualifiedAccess>]
module Foo5688 =
    let foo: Foo5688 = Foo5688.Foo Foo5687.foo

    let tryGetFoo (foo: Foo5688) : Foo5687 option =
        match foo with
        | Foo5688.Foo foo -> Some foo
        | Foo5688.Bar -> None

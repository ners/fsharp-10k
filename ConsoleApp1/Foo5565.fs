namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5565 =
    | Foo of Foo5564
    | Bar

[<RequireQualifiedAccess>]
module Foo5565 =
    let foo: Foo5565 = Foo5565.Foo Foo5564.foo

    let tryGetFoo (foo: Foo5565) : Foo5564 option =
        match foo with
        | Foo5565.Foo foo -> Some foo
        | Foo5565.Bar -> None

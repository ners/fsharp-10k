namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5753 =
    | Foo of Foo5752
    | Bar

[<RequireQualifiedAccess>]
module Foo5753 =
    let foo: Foo5753 = Foo5753.Foo Foo5752.foo

    let tryGetFoo (foo: Foo5753) : Foo5752 option =
        match foo with
        | Foo5753.Foo foo -> Some foo
        | Foo5753.Bar -> None

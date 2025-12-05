namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4753 =
    | Foo of Foo4752
    | Bar

[<RequireQualifiedAccess>]
module Foo4753 =
    let foo: Foo4753 = Foo4753.Foo Foo4752.foo

    let tryGetFoo (foo: Foo4753) : Foo4752 option =
        match foo with
        | Foo4753.Foo foo -> Some foo
        | Foo4753.Bar -> None

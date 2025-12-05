namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo582 =
    | Foo of Foo581
    | Bar

[<RequireQualifiedAccess>]
module Foo582 =
    let foo: Foo582 = Foo582.Foo Foo581.foo

    let tryGetFoo (foo: Foo582) : Foo581 option =
        match foo with
        | Foo582.Foo foo -> Some foo
        | Foo582.Bar -> None

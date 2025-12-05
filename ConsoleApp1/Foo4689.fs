namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4689 =
    | Foo of Foo4688
    | Bar

[<RequireQualifiedAccess>]
module Foo4689 =
    let foo: Foo4689 = Foo4689.Foo Foo4688.foo

    let tryGetFoo (foo: Foo4689) : Foo4688 option =
        match foo with
        | Foo4689.Foo foo -> Some foo
        | Foo4689.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4642 =
    | Foo of Foo4641
    | Bar

[<RequireQualifiedAccess>]
module Foo4642 =
    let foo: Foo4642 = Foo4642.Foo Foo4641.foo

    let tryGetFoo (foo: Foo4642) : Foo4641 option =
        match foo with
        | Foo4642.Foo foo -> Some foo
        | Foo4642.Bar -> None

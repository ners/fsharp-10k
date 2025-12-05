namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4674 =
    | Foo of Foo4673
    | Bar

[<RequireQualifiedAccess>]
module Foo4674 =
    let foo: Foo4674 = Foo4674.Foo Foo4673.foo

    let tryGetFoo (foo: Foo4674) : Foo4673 option =
        match foo with
        | Foo4674.Foo foo -> Some foo
        | Foo4674.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4841 =
    | Foo of Foo4840
    | Bar

[<RequireQualifiedAccess>]
module Foo4841 =
    let foo: Foo4841 = Foo4841.Foo Foo4840.foo

    let tryGetFoo (foo: Foo4841) : Foo4840 option =
        match foo with
        | Foo4841.Foo foo -> Some foo
        | Foo4841.Bar -> None

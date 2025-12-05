namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5038 =
    | Foo of Foo5037
    | Bar

[<RequireQualifiedAccess>]
module Foo5038 =
    let foo: Foo5038 = Foo5038.Foo Foo5037.foo

    let tryGetFoo (foo: Foo5038) : Foo5037 option =
        match foo with
        | Foo5038.Foo foo -> Some foo
        | Foo5038.Bar -> None

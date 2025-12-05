namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5121 =
    | Foo of Foo5120
    | Bar

[<RequireQualifiedAccess>]
module Foo5121 =
    let foo: Foo5121 = Foo5121.Foo Foo5120.foo

    let tryGetFoo (foo: Foo5121) : Foo5120 option =
        match foo with
        | Foo5121.Foo foo -> Some foo
        | Foo5121.Bar -> None

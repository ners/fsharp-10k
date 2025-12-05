namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5264 =
    | Foo of Foo5263
    | Bar

[<RequireQualifiedAccess>]
module Foo5264 =
    let foo: Foo5264 = Foo5264.Foo Foo5263.foo

    let tryGetFoo (foo: Foo5264) : Foo5263 option =
        match foo with
        | Foo5264.Foo foo -> Some foo
        | Foo5264.Bar -> None

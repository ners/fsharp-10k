namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5650 =
    | Foo of Foo5649
    | Bar

[<RequireQualifiedAccess>]
module Foo5650 =
    let foo: Foo5650 = Foo5650.Foo Foo5649.foo

    let tryGetFoo (foo: Foo5650) : Foo5649 option =
        match foo with
        | Foo5650.Foo foo -> Some foo
        | Foo5650.Bar -> None

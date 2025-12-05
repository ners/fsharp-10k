namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5390 =
    | Foo of Foo5389
    | Bar

[<RequireQualifiedAccess>]
module Foo5390 =
    let foo: Foo5390 = Foo5390.Foo Foo5389.foo

    let tryGetFoo (foo: Foo5390) : Foo5389 option =
        match foo with
        | Foo5390.Foo foo -> Some foo
        | Foo5390.Bar -> None

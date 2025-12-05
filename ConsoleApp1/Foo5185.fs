namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5185 =
    | Foo of Foo5184
    | Bar

[<RequireQualifiedAccess>]
module Foo5185 =
    let foo: Foo5185 = Foo5185.Foo Foo5184.foo

    let tryGetFoo (foo: Foo5185) : Foo5184 option =
        match foo with
        | Foo5185.Foo foo -> Some foo
        | Foo5185.Bar -> None

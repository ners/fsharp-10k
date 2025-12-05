namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5027 =
    | Foo of Foo5026
    | Bar

[<RequireQualifiedAccess>]
module Foo5027 =
    let foo: Foo5027 = Foo5027.Foo Foo5026.foo

    let tryGetFoo (foo: Foo5027) : Foo5026 option =
        match foo with
        | Foo5027.Foo foo -> Some foo
        | Foo5027.Bar -> None

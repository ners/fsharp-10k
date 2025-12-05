namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5314 =
    | Foo of Foo5313
    | Bar

[<RequireQualifiedAccess>]
module Foo5314 =
    let foo: Foo5314 = Foo5314.Foo Foo5313.foo

    let tryGetFoo (foo: Foo5314) : Foo5313 option =
        match foo with
        | Foo5314.Foo foo -> Some foo
        | Foo5314.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5375 =
    | Foo of Foo5374
    | Bar

[<RequireQualifiedAccess>]
module Foo5375 =
    let foo: Foo5375 = Foo5375.Foo Foo5374.foo

    let tryGetFoo (foo: Foo5375) : Foo5374 option =
        match foo with
        | Foo5375.Foo foo -> Some foo
        | Foo5375.Bar -> None

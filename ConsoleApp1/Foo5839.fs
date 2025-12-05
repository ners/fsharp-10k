namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5839 =
    | Foo of Foo5838
    | Bar

[<RequireQualifiedAccess>]
module Foo5839 =
    let foo: Foo5839 = Foo5839.Foo Foo5838.foo

    let tryGetFoo (foo: Foo5839) : Foo5838 option =
        match foo with
        | Foo5839.Foo foo -> Some foo
        | Foo5839.Bar -> None

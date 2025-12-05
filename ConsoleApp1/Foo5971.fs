namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5971 =
    | Foo of Foo5970
    | Bar

[<RequireQualifiedAccess>]
module Foo5971 =
    let foo: Foo5971 = Foo5971.Foo Foo5970.foo

    let tryGetFoo (foo: Foo5971) : Foo5970 option =
        match foo with
        | Foo5971.Foo foo -> Some foo
        | Foo5971.Bar -> None

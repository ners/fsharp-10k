namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5888 =
    | Foo of Foo5887
    | Bar

[<RequireQualifiedAccess>]
module Foo5888 =
    let foo: Foo5888 = Foo5888.Foo Foo5887.foo

    let tryGetFoo (foo: Foo5888) : Foo5887 option =
        match foo with
        | Foo5888.Foo foo -> Some foo
        | Foo5888.Bar -> None

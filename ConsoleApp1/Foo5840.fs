namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5840 =
    | Foo of Foo5839
    | Bar

[<RequireQualifiedAccess>]
module Foo5840 =
    let foo: Foo5840 = Foo5840.Foo Foo5839.foo

    let tryGetFoo (foo: Foo5840) : Foo5839 option =
        match foo with
        | Foo5840.Foo foo -> Some foo
        | Foo5840.Bar -> None

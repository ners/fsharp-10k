namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5244 =
    | Foo of Foo5243
    | Bar

[<RequireQualifiedAccess>]
module Foo5244 =
    let foo: Foo5244 = Foo5244.Foo Foo5243.foo

    let tryGetFoo (foo: Foo5244) : Foo5243 option =
        match foo with
        | Foo5244.Foo foo -> Some foo
        | Foo5244.Bar -> None

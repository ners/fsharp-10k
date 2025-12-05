namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5171 =
    | Foo of Foo5170
    | Bar

[<RequireQualifiedAccess>]
module Foo5171 =
    let foo: Foo5171 = Foo5171.Foo Foo5170.foo

    let tryGetFoo (foo: Foo5171) : Foo5170 option =
        match foo with
        | Foo5171.Foo foo -> Some foo
        | Foo5171.Bar -> None

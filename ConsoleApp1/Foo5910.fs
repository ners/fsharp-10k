namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5910 =
    | Foo of Foo5909
    | Bar

[<RequireQualifiedAccess>]
module Foo5910 =
    let foo: Foo5910 = Foo5910.Foo Foo5909.foo

    let tryGetFoo (foo: Foo5910) : Foo5909 option =
        match foo with
        | Foo5910.Foo foo -> Some foo
        | Foo5910.Bar -> None

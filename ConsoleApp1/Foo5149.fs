namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5149 =
    | Foo of Foo5148
    | Bar

[<RequireQualifiedAccess>]
module Foo5149 =
    let foo: Foo5149 = Foo5149.Foo Foo5148.foo

    let tryGetFoo (foo: Foo5149) : Foo5148 option =
        match foo with
        | Foo5149.Foo foo -> Some foo
        | Foo5149.Bar -> None

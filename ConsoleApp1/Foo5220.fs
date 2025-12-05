namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5220 =
    | Foo of Foo5219
    | Bar

[<RequireQualifiedAccess>]
module Foo5220 =
    let foo: Foo5220 = Foo5220.Foo Foo5219.foo

    let tryGetFoo (foo: Foo5220) : Foo5219 option =
        match foo with
        | Foo5220.Foo foo -> Some foo
        | Foo5220.Bar -> None

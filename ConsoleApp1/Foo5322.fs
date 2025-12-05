namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5322 =
    | Foo of Foo5321
    | Bar

[<RequireQualifiedAccess>]
module Foo5322 =
    let foo: Foo5322 = Foo5322.Foo Foo5321.foo

    let tryGetFoo (foo: Foo5322) : Foo5321 option =
        match foo with
        | Foo5322.Foo foo -> Some foo
        | Foo5322.Bar -> None

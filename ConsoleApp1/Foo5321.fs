namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5321 =
    | Foo of Foo5320
    | Bar

[<RequireQualifiedAccess>]
module Foo5321 =
    let foo: Foo5321 = Foo5321.Foo Foo5320.foo

    let tryGetFoo (foo: Foo5321) : Foo5320 option =
        match foo with
        | Foo5321.Foo foo -> Some foo
        | Foo5321.Bar -> None

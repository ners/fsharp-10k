namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5181 =
    | Foo of Foo5180
    | Bar

[<RequireQualifiedAccess>]
module Foo5181 =
    let foo: Foo5181 = Foo5181.Foo Foo5180.foo

    let tryGetFoo (foo: Foo5181) : Foo5180 option =
        match foo with
        | Foo5181.Foo foo -> Some foo
        | Foo5181.Bar -> None

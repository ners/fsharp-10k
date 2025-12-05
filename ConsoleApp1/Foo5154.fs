namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5154 =
    | Foo of Foo5153
    | Bar

[<RequireQualifiedAccess>]
module Foo5154 =
    let foo: Foo5154 = Foo5154.Foo Foo5153.foo

    let tryGetFoo (foo: Foo5154) : Foo5153 option =
        match foo with
        | Foo5154.Foo foo -> Some foo
        | Foo5154.Bar -> None

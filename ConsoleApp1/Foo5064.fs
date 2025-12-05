namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5064 =
    | Foo of Foo5063
    | Bar

[<RequireQualifiedAccess>]
module Foo5064 =
    let foo: Foo5064 = Foo5064.Foo Foo5063.foo

    let tryGetFoo (foo: Foo5064) : Foo5063 option =
        match foo with
        | Foo5064.Foo foo -> Some foo
        | Foo5064.Bar -> None

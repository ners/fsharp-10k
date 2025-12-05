namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1064 =
    | Foo of Foo1063
    | Bar

[<RequireQualifiedAccess>]
module Foo1064 =
    let foo: Foo1064 = Foo1064.Foo Foo1063.foo

    let tryGetFoo (foo: Foo1064) : Foo1063 option =
        match foo with
        | Foo1064.Foo foo -> Some foo
        | Foo1064.Bar -> None

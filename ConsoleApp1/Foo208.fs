namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo208 =
    | Foo of Foo207
    | Bar

[<RequireQualifiedAccess>]
module Foo208 =
    let foo: Foo208 = Foo208.Foo Foo207.foo

    let tryGetFoo (foo: Foo208) : Foo207 option =
        match foo with
        | Foo208.Foo foo -> Some foo
        | Foo208.Bar -> None

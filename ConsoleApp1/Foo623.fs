namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo623 =
    | Foo of Foo622
    | Bar

[<RequireQualifiedAccess>]
module Foo623 =
    let foo: Foo623 = Foo623.Foo Foo622.foo

    let tryGetFoo (foo: Foo623) : Foo622 option =
        match foo with
        | Foo623.Foo foo -> Some foo
        | Foo623.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo919 =
    | Foo of Foo918
    | Bar

[<RequireQualifiedAccess>]
module Foo919 =
    let foo: Foo919 = Foo919.Foo Foo918.foo

    let tryGetFoo (foo: Foo919) : Foo918 option =
        match foo with
        | Foo919.Foo foo -> Some foo
        | Foo919.Bar -> None

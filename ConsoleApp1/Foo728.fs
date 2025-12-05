namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo728 =
    | Foo of Foo727
    | Bar

[<RequireQualifiedAccess>]
module Foo728 =
    let foo: Foo728 = Foo728.Foo Foo727.foo

    let tryGetFoo (foo: Foo728) : Foo727 option =
        match foo with
        | Foo728.Foo foo -> Some foo
        | Foo728.Bar -> None

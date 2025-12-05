namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo729 =
    | Foo of Foo728
    | Bar

[<RequireQualifiedAccess>]
module Foo729 =
    let foo: Foo729 = Foo729.Foo Foo728.foo

    let tryGetFoo (foo: Foo729) : Foo728 option =
        match foo with
        | Foo729.Foo foo -> Some foo
        | Foo729.Bar -> None

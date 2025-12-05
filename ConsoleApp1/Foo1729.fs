namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1729 =
    | Foo of Foo1728
    | Bar

[<RequireQualifiedAccess>]
module Foo1729 =
    let foo: Foo1729 = Foo1729.Foo Foo1728.foo

    let tryGetFoo (foo: Foo1729) : Foo1728 option =
        match foo with
        | Foo1729.Foo foo -> Some foo
        | Foo1729.Bar -> None

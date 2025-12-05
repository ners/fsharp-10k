namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3591 =
    | Foo of Foo3590
    | Bar

[<RequireQualifiedAccess>]
module Foo3591 =
    let foo: Foo3591 = Foo3591.Foo Foo3590.foo

    let tryGetFoo (foo: Foo3591) : Foo3590 option =
        match foo with
        | Foo3591.Foo foo -> Some foo
        | Foo3591.Bar -> None

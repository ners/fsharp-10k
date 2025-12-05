namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5693 =
    | Foo of Foo5692
    | Bar

[<RequireQualifiedAccess>]
module Foo5693 =
    let foo: Foo5693 = Foo5693.Foo Foo5692.foo

    let tryGetFoo (foo: Foo5693) : Foo5692 option =
        match foo with
        | Foo5693.Foo foo -> Some foo
        | Foo5693.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5692 =
    | Foo of Foo5691
    | Bar

[<RequireQualifiedAccess>]
module Foo5692 =
    let foo: Foo5692 = Foo5692.Foo Foo5691.foo

    let tryGetFoo (foo: Foo5692) : Foo5691 option =
        match foo with
        | Foo5692.Foo foo -> Some foo
        | Foo5692.Bar -> None

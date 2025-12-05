namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3692 =
    | Foo of Foo3691
    | Bar

[<RequireQualifiedAccess>]
module Foo3692 =
    let foo: Foo3692 = Foo3692.Foo Foo3691.foo

    let tryGetFoo (foo: Foo3692) : Foo3691 option =
        match foo with
        | Foo3692.Foo foo -> Some foo
        | Foo3692.Bar -> None

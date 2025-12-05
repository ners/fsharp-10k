namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3693 =
    | Foo of Foo3692
    | Bar

[<RequireQualifiedAccess>]
module Foo3693 =
    let foo: Foo3693 = Foo3693.Foo Foo3692.foo

    let tryGetFoo (foo: Foo3693) : Foo3692 option =
        match foo with
        | Foo3693.Foo foo -> Some foo
        | Foo3693.Bar -> None

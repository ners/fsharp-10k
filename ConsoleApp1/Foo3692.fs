namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3692 = Foo of Foo3691 | Bar

[<RequireQualifiedAccess>]
module Foo3692 =
    let foo: Foo3692 = Foo3692.Foo Foo3691.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3693 = Foo of Foo3692 | Bar

[<RequireQualifiedAccess>]
module Foo3693 =
    let foo: Foo3693 = Foo3693.Foo Foo3692.foo

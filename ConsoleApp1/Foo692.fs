namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo692 = Foo of Foo691 | Bar

[<RequireQualifiedAccess>]
module Foo692 =
    let foo: Foo692 = Foo692.Foo Foo691.foo

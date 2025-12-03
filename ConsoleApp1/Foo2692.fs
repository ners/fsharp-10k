namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2692 = Foo of Foo2691 | Bar

[<RequireQualifiedAccess>]
module Foo2692 =
    let foo: Foo2692 = Foo2692.Foo Foo2691.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8692 = Foo of Foo8691 | Bar

[<RequireQualifiedAccess>]
module Foo8692 =
    let foo: Foo8692 = Foo8692.Foo Foo8691.foo

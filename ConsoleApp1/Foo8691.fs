namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8691 = Foo of Foo8690 | Bar

[<RequireQualifiedAccess>]
module Foo8691 =
    let foo: Foo8691 = Foo8691.Foo Foo8690.foo

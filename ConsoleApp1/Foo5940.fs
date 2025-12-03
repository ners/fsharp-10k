namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5940 = Foo of Foo5939 | Bar

[<RequireQualifiedAccess>]
module Foo5940 =
    let foo: Foo5940 = Foo5940.Foo Foo5939.foo

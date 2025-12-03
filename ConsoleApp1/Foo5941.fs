namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5941 = Foo of Foo5940 | Bar

[<RequireQualifiedAccess>]
module Foo5941 =
    let foo: Foo5941 = Foo5941.Foo Foo5940.foo

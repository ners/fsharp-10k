namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5952 = Foo of Foo5951 | Bar

[<RequireQualifiedAccess>]
module Foo5952 =
    let foo: Foo5952 = Foo5952.Foo Foo5951.foo

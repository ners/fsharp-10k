namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1928 = Foo of Foo1927 | Bar

[<RequireQualifiedAccess>]
module Foo1928 =
    let foo: Foo1928 = Foo1928.Foo Foo1927.foo

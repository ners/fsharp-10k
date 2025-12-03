namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1889 = Foo of Foo1888 | Bar

[<RequireQualifiedAccess>]
module Foo1889 =
    let foo: Foo1889 = Foo1889.Foo Foo1888.foo

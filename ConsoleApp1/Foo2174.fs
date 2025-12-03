namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2174 = Foo of Foo2173 | Bar

[<RequireQualifiedAccess>]
module Foo2174 =
    let foo: Foo2174 = Foo2174.Foo Foo2173.foo

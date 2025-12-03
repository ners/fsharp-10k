namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1978 = Foo of Foo1977 | Bar

[<RequireQualifiedAccess>]
module Foo1978 =
    let foo: Foo1978 = Foo1978.Foo Foo1977.foo

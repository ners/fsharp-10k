namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2094 = Foo of Foo2093 | Bar

[<RequireQualifiedAccess>]
module Foo2094 =
    let foo: Foo2094 = Foo2094.Foo Foo2093.foo

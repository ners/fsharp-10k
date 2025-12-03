namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1932 = Foo of Foo1931 | Bar

[<RequireQualifiedAccess>]
module Foo1932 =
    let foo: Foo1932 = Foo1932.Foo Foo1931.foo

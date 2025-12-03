namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1933 = Foo of Foo1932 | Bar

[<RequireQualifiedAccess>]
module Foo1933 =
    let foo: Foo1933 = Foo1933.Foo Foo1932.foo

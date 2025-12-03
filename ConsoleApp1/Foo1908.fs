namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1908 = Foo of Foo1907 | Bar

[<RequireQualifiedAccess>]
module Foo1908 =
    let foo: Foo1908 = Foo1908.Foo Foo1907.foo

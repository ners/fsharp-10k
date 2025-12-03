namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1804 = Foo of Foo1803 | Bar

[<RequireQualifiedAccess>]
module Foo1804 =
    let foo: Foo1804 = Foo1804.Foo Foo1803.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1915 = Foo of Foo1914 | Bar

[<RequireQualifiedAccess>]
module Foo1915 =
    let foo: Foo1915 = Foo1915.Foo Foo1914.foo

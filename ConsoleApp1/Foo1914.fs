namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1914 = Foo of Foo1913 | Bar

[<RequireQualifiedAccess>]
module Foo1914 =
    let foo: Foo1914 = Foo1914.Foo Foo1913.foo

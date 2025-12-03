namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1930 = Foo of Foo1929 | Bar

[<RequireQualifiedAccess>]
module Foo1930 =
    let foo: Foo1930 = Foo1930.Foo Foo1929.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1912 = Foo of Foo1911 | Bar

[<RequireQualifiedAccess>]
module Foo1912 =
    let foo: Foo1912 = Foo1912.Foo Foo1911.foo

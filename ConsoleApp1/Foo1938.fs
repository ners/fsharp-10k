namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1938 = Foo of Foo1937 | Bar

[<RequireQualifiedAccess>]
module Foo1938 =
    let foo: Foo1938 = Foo1938.Foo Foo1937.foo

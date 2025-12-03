namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1940 = Foo of Foo1939 | Bar

[<RequireQualifiedAccess>]
module Foo1940 =
    let foo: Foo1940 = Foo1940.Foo Foo1939.foo

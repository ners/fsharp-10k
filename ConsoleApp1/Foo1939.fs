namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1939 = Foo of Foo1938 | Bar

[<RequireQualifiedAccess>]
module Foo1939 =
    let foo: Foo1939 = Foo1939.Foo Foo1938.foo

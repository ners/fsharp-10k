namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1943 = Foo of Foo1942 | Bar

[<RequireQualifiedAccess>]
module Foo1943 =
    let foo: Foo1943 = Foo1943.Foo Foo1942.foo

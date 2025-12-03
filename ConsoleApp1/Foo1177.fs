namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1177 = Foo of Foo1176 | Bar

[<RequireQualifiedAccess>]
module Foo1177 =
    let foo: Foo1177 = Foo1177.Foo Foo1176.foo

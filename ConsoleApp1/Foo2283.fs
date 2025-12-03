namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2283 = Foo of Foo2282 | Bar

[<RequireQualifiedAccess>]
module Foo2283 =
    let foo: Foo2283 = Foo2283.Foo Foo2282.foo

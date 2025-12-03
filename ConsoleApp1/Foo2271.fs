namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2271 = Foo of Foo2270 | Bar

[<RequireQualifiedAccess>]
module Foo2271 =
    let foo: Foo2271 = Foo2271.Foo Foo2270.foo

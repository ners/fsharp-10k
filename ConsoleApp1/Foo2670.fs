namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2670 = Foo of Foo2669 | Bar

[<RequireQualifiedAccess>]
module Foo2670 =
    let foo: Foo2670 = Foo2670.Foo Foo2669.foo

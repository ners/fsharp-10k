namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2332 = Foo of Foo2331 | Bar

[<RequireQualifiedAccess>]
module Foo2332 =
    let foo: Foo2332 = Foo2332.Foo Foo2331.foo

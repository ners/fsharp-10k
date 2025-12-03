namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo310 = Foo of Foo309 | Bar

[<RequireQualifiedAccess>]
module Foo310 =
    let foo: Foo310 = Foo310.Foo Foo309.foo

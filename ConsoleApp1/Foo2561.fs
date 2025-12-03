namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2561 = Foo of Foo2560 | Bar

[<RequireQualifiedAccess>]
module Foo2561 =
    let foo: Foo2561 = Foo2561.Foo Foo2560.foo

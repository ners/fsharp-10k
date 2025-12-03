namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2222 = Foo of Foo2221 | Bar

[<RequireQualifiedAccess>]
module Foo2222 =
    let foo: Foo2222 = Foo2222.Foo Foo2221.foo

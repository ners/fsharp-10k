namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2932 = Foo of Foo2931 | Bar

[<RequireQualifiedAccess>]
module Foo2932 =
    let foo: Foo2932 = Foo2932.Foo Foo2931.foo

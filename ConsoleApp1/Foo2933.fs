namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2933 = Foo of Foo2932 | Bar

[<RequireQualifiedAccess>]
module Foo2933 =
    let foo: Foo2933 = Foo2933.Foo Foo2932.foo

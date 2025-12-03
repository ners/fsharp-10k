namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2936 = Foo of Foo2935 | Bar

[<RequireQualifiedAccess>]
module Foo2936 =
    let foo: Foo2936 = Foo2936.Foo Foo2935.foo

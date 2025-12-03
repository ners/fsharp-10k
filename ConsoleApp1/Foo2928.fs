namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2928 = Foo of Foo2927 | Bar

[<RequireQualifiedAccess>]
module Foo2928 =
    let foo: Foo2928 = Foo2928.Foo Foo2927.foo

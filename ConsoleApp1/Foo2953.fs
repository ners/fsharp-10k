namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2953 = Foo of Foo2952 | Bar

[<RequireQualifiedAccess>]
module Foo2953 =
    let foo: Foo2953 = Foo2953.Foo Foo2952.foo

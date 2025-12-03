namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8953 = Foo of Foo8952 | Bar

[<RequireQualifiedAccess>]
module Foo8953 =
    let foo: Foo8953 = Foo8953.Foo Foo8952.foo

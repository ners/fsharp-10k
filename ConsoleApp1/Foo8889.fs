namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8889 = Foo of Foo8888 | Bar

[<RequireQualifiedAccess>]
module Foo8889 =
    let foo: Foo8889 = Foo8889.Foo Foo8888.foo

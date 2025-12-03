namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8933 = Foo of Foo8932 | Bar

[<RequireQualifiedAccess>]
module Foo8933 =
    let foo: Foo8933 = Foo8933.Foo Foo8932.foo

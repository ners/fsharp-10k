namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8790 = Foo of Foo8789 | Bar

[<RequireQualifiedAccess>]
module Foo8790 =
    let foo: Foo8790 = Foo8790.Foo Foo8789.foo

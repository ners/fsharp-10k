namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8059 = Foo of Foo8058 | Bar

[<RequireQualifiedAccess>]
module Foo8059 =
    let foo: Foo8059 = Foo8059.Foo Foo8058.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8985 = Foo of Foo8984 | Bar

[<RequireQualifiedAccess>]
module Foo8985 =
    let foo: Foo8985 = Foo8985.Foo Foo8984.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8986 = Foo of Foo8985 | Bar

[<RequireQualifiedAccess>]
module Foo8986 =
    let foo: Foo8986 = Foo8986.Foo Foo8985.foo

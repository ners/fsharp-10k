namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8460 = Foo of Foo8459 | Bar

[<RequireQualifiedAccess>]
module Foo8460 =
    let foo: Foo8460 = Foo8460.Foo Foo8459.foo

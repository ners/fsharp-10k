namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo836 = Foo of Foo835 | Bar

[<RequireQualifiedAccess>]
module Foo836 =
    let foo: Foo836 = Foo836.Foo Foo835.foo

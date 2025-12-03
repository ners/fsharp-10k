namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo837 = Foo of Foo836 | Bar

[<RequireQualifiedAccess>]
module Foo837 =
    let foo: Foo837 = Foo837.Foo Foo836.foo

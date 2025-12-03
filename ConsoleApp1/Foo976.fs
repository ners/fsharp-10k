namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo976 = Foo of Foo975 | Bar

[<RequireQualifiedAccess>]
module Foo976 =
    let foo: Foo976 = Foo976.Foo Foo975.foo

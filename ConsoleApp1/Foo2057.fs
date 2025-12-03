namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2057 = Foo of Foo2056 | Bar

[<RequireQualifiedAccess>]
module Foo2057 =
    let foo: Foo2057 = Foo2057.Foo Foo2056.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9031 = Foo of Foo9030 | Bar

[<RequireQualifiedAccess>]
module Foo9031 =
    let foo: Foo9031 = Foo9031.Foo Foo9030.foo

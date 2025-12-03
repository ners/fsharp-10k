namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo977 = Foo of Foo976 | Bar

[<RequireQualifiedAccess>]
module Foo977 =
    let foo: Foo977 = Foo977.Foo Foo976.foo

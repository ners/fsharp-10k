namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8651 = Foo of Foo8650 | Bar

[<RequireQualifiedAccess>]
module Foo8651 =
    let foo: Foo8651 = Foo8651.Foo Foo8650.foo

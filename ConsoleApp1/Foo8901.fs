namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8901 = Foo of Foo8900 | Bar

[<RequireQualifiedAccess>]
module Foo8901 =
    let foo: Foo8901 = Foo8901.Foo Foo8900.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8961 = Foo of Foo8960 | Bar

[<RequireQualifiedAccess>]
module Foo8961 =
    let foo: Foo8961 = Foo8961.Foo Foo8960.foo

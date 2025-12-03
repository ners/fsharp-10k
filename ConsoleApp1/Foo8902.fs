namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8902 = Foo of Foo8901 | Bar

[<RequireQualifiedAccess>]
module Foo8902 =
    let foo: Foo8902 = Foo8902.Foo Foo8901.foo

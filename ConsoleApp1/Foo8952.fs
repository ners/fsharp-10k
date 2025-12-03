namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8952 = Foo of Foo8951 | Bar

[<RequireQualifiedAccess>]
module Foo8952 =
    let foo: Foo8952 = Foo8952.Foo Foo8951.foo

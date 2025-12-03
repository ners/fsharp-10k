namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8978 = Foo of Foo8977 | Bar

[<RequireQualifiedAccess>]
module Foo8978 =
    let foo: Foo8978 = Foo8978.Foo Foo8977.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8248 = Foo of Foo8247 | Bar

[<RequireQualifiedAccess>]
module Foo8248 =
    let foo: Foo8248 = Foo8248.Foo Foo8247.foo

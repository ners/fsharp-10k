namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8221 = Foo of Foo8220 | Bar

[<RequireQualifiedAccess>]
module Foo8221 =
    let foo: Foo8221 = Foo8221.Foo Foo8220.foo

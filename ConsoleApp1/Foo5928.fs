namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5928 = Foo of Foo5927 | Bar

[<RequireQualifiedAccess>]
module Foo5928 =
    let foo: Foo5928 = Foo5928.Foo Foo5927.foo

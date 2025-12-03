namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5929 = Foo of Foo5928 | Bar

[<RequireQualifiedAccess>]
module Foo5929 =
    let foo: Foo5929 = Foo5929.Foo Foo5928.foo

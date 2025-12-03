namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo937 = Foo of Foo936 | Bar

[<RequireQualifiedAccess>]
module Foo937 =
    let foo: Foo937 = Foo937.Foo Foo936.foo

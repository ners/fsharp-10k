namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8495 = Foo of Foo8494 | Bar

[<RequireQualifiedAccess>]
module Foo8495 =
    let foo: Foo8495 = Foo8495.Foo Foo8494.foo

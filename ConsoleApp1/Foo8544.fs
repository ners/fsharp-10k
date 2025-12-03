namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8544 = Foo of Foo8543 | Bar

[<RequireQualifiedAccess>]
module Foo8544 =
    let foo: Foo8544 = Foo8544.Foo Foo8543.foo

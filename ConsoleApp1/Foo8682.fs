namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8682 = Foo of Foo8681 | Bar

[<RequireQualifiedAccess>]
module Foo8682 =
    let foo: Foo8682 = Foo8682.Foo Foo8681.foo

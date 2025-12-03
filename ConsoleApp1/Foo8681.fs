namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8681 = Foo of Foo8680 | Bar

[<RequireQualifiedAccess>]
module Foo8681 =
    let foo: Foo8681 = Foo8681.Foo Foo8680.foo

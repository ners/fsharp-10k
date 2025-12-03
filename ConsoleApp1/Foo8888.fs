namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8888 = Foo of Foo8887 | Bar

[<RequireQualifiedAccess>]
module Foo8888 =
    let foo: Foo8888 = Foo8888.Foo Foo8887.foo

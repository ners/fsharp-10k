namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo935 = Foo of Foo934 | Bar

[<RequireQualifiedAccess>]
module Foo935 =
    let foo: Foo935 = Foo935.Foo Foo934.foo

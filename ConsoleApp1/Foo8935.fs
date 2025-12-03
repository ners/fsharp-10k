namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8935 = Foo of Foo8934 | Bar

[<RequireQualifiedAccess>]
module Foo8935 =
    let foo: Foo8935 = Foo8935.Foo Foo8934.foo

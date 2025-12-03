namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8127 = Foo of Foo8126 | Bar

[<RequireQualifiedAccess>]
module Foo8127 =
    let foo: Foo8127 = Foo8127.Foo Foo8126.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8555 = Foo of Foo8554 | Bar

[<RequireQualifiedAccess>]
module Foo8555 =
    let foo: Foo8555 = Foo8555.Foo Foo8554.foo

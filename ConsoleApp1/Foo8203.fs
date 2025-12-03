namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8203 = Foo of Foo8202 | Bar

[<RequireQualifiedAccess>]
module Foo8203 =
    let foo: Foo8203 = Foo8203.Foo Foo8202.foo

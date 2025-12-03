namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8996 = Foo of Foo8995 | Bar

[<RequireQualifiedAccess>]
module Foo8996 =
    let foo: Foo8996 = Foo8996.Foo Foo8995.foo

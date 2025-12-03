namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8999 = Foo of Foo8998 | Bar

[<RequireQualifiedAccess>]
module Foo8999 =
    let foo: Foo8999 = Foo8999.Foo Foo8998.foo

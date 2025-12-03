namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8217 = Foo of Foo8216 | Bar

[<RequireQualifiedAccess>]
module Foo8217 =
    let foo: Foo8217 = Foo8217.Foo Foo8216.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8218 = Foo of Foo8217 | Bar

[<RequireQualifiedAccess>]
module Foo8218 =
    let foo: Foo8218 = Foo8218.Foo Foo8217.foo

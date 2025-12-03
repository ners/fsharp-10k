namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5859 = Foo of Foo5858 | Bar

[<RequireQualifiedAccess>]
module Foo5859 =
    let foo: Foo5859 = Foo5859.Foo Foo5858.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2009 = Foo of Foo2008 | Bar

[<RequireQualifiedAccess>]
module Foo2009 =
    let foo: Foo2009 = Foo2009.Foo Foo2008.foo

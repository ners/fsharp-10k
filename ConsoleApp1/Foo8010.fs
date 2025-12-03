namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8010 = Foo of Foo8009 | Bar

[<RequireQualifiedAccess>]
module Foo8010 =
    let foo: Foo8010 = Foo8010.Foo Foo8009.foo

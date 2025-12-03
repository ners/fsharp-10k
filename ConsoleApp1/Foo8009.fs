namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8009 = Foo of Foo8008 | Bar

[<RequireQualifiedAccess>]
module Foo8009 =
    let foo: Foo8009 = Foo8009.Foo Foo8008.foo

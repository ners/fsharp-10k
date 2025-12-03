namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8303 = Foo of Foo8302 | Bar

[<RequireQualifiedAccess>]
module Foo8303 =
    let foo: Foo8303 = Foo8303.Foo Foo8302.foo

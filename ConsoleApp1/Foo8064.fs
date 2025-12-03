namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8064 = Foo of Foo8063 | Bar

[<RequireQualifiedAccess>]
module Foo8064 =
    let foo: Foo8064 = Foo8064.Foo Foo8063.foo

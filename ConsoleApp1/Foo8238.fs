namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8238 = Foo of Foo8237 | Bar

[<RequireQualifiedAccess>]
module Foo8238 =
    let foo: Foo8238 = Foo8238.Foo Foo8237.foo

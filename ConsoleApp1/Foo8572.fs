namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8572 = Foo of Foo8571 | Bar

[<RequireQualifiedAccess>]
module Foo8572 =
    let foo: Foo8572 = Foo8572.Foo Foo8571.foo

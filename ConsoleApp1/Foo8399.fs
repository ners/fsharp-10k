namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8399 = Foo of Foo8398 | Bar

[<RequireQualifiedAccess>]
module Foo8399 =
    let foo: Foo8399 = Foo8399.Foo Foo8398.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8208 = Foo of Foo8207 | Bar

[<RequireQualifiedAccess>]
module Foo8208 =
    let foo: Foo8208 = Foo8208.Foo Foo8207.foo

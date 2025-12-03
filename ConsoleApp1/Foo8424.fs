namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8424 = Foo of Foo8423 | Bar

[<RequireQualifiedAccess>]
module Foo8424 =
    let foo: Foo8424 = Foo8424.Foo Foo8423.foo
